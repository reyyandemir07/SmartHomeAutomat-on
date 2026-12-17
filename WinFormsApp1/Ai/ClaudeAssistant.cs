using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using WinFormsApp1.Services;

namespace WinFormsApp1.Ai
{
    /// <summary>
    /// Anthropic Claude API ile çalışan asistan. Messages API'ye araç (tool) tanımlarını gönderir;
    /// model bir araç çağırdığında aracı yerelde çalıştırıp sonucu geri yollar ve model
    /// son cevabını verene kadar bu döngüyü sürdürür.
    /// Kimlik bilgisi koda yazılmaz: SDK ANTHROPIC_API_KEY ortam değişkenini (veya
    /// "ant auth login" oturumunu) kendisi okur.
    /// </summary>
    public class ClaudeAssistant : IAiAssistant
    {
        private const string Model = "claude-opus-5-5";
        private const int MaxToolRounds = 8;

        private const string SystemPrompt =
            "Sen bir akıllı ev uygulamasının asistanısın. Kullanıcıyla Türkçe, kısa ve samimi konuş. " +
            "Cihazları yalnızca sana verilen araçlarla kontrol edebilirsin. Bir cihazı değiştirmeden önce " +
            "list_devices ile doğru cihazı ve id'sini bul; birden fazla cihaz eşleşiyor ve istek belirsizse " +
            "hangisini kastettiğini sor. İşlemden sonra ne yaptığını tek cümleyle özetle. " +
            "Bir araç hata döndürürse nedenini kullanıcıya açıkla. Akıllı evle ilgisiz konularda kısaca " +
            "yardımcı olamayacağını söyle.";

        private const string EnergyPrompt =
            "Evdeki cihazların şu anki durumuna list_devices ile bak ve enerji tasarrufu için en fazla 5 " +
            "somut öneri yaz. Her öneride hangi cihaz olduğunu ve yaklaşık kaç watt tasarruf edileceğini belirt. " +
            "Toplam anlık tüketimi de söyle. Hiçbir cihazı değiştirme, yalnızca öneri ver.";

        private AnthropicClient? _client;
        private readonly Dictionary<string, AssistantTool> _tools;
        private readonly List<BetaMessageParam> _history = new();
        private readonly ActivityLogService? _log;

        public ClaudeAssistant(DeviceService devices, ActivityLogService? log = null)
        {
            _log = log;
            var tools = new AssistantTool[]
            {
                new ListDevicesTool(devices),
                new SetDevicePowerTool(devices),
                new SetDeviceValueTool(devices)
            };
            _tools = tools.ToDictionary(t => t.Name);
        }

        public async Task<AssistantReply> AskAsync(string message, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Mesaj boş olamaz.", nameof(message));

            AssistantReply reply = await RunAsync(_history, message.Trim(), _tools.Values, cancellationToken);
            WriteLog($"Komut: \"{message.Trim()}\" ({reply.Actions.Count} işlem)");
            return reply;
        }

        public Task<AssistantReply> GetEnergyAdviceAsync(CancellationToken cancellationToken = default)
        {
            // Öneri ayrı bir konuşmada üretilir ve yalnızca okuma aracı verilir: cihazlar değişemez.
            var readOnly = _tools.Values.OfType<ListDevicesTool>();
            return RunAsync(new List<BetaMessageParam>(), EnergyPrompt, readOnly, cancellationToken);
        }

        public void Reset() => _history.Clear();

        private void WriteLog(string message)
        {
            try
            {
                _log?.Write(Models.ActivityCategory.Assistant, message);
            }
            catch
            {
                // Günlük yazılamaması asistanın cevabını engellememeli.
            }
        }

        /// <summary>İstek → araç çalıştırma → sonuç döngüsü.</summary>
        private async Task<AssistantReply> RunAsync(List<BetaMessageParam> messages, string userText,
            IEnumerable<AssistantTool> tools, CancellationToken cancellationToken)
        {
            int startCount = messages.Count;
            messages.Add(new BetaUserMessageParam { Content = userText });

            var available = tools.ToDictionary(t => t.Name);
            List<BetaToolUnion> toolDefinitions = available.Values.Select(ToDefinition).ToList();
            var actions = new List<string>();
            bool changed = false;

            try
            {
                for (int round = 0; round < MaxToolRounds; round++)
                {
                    _client ??= CreateClient();
                    BetaMessage response = await _client.Beta.Messages.Create(new MessageCreateParams
                    {
                        Model = Model,
                        MaxTokens = 16000,
                        System = SystemPrompt,
                        OutputConfig = new BetaOutputConfig { Effort = Effort.Low },
                        // Güvenlik sınıflandırıcısı reddederse uygun bir modele otomatik geçilir.
                        Betas = ["server-side-fallback-2026-07-01"],
                        Fallbacks = new Default(),
                        Tools = toolDefinitions,
                        Messages = messages
                    }, cancellationToken);

                    string stop = response.StopReason?.Raw() ?? string.Empty;
                    if (stop == "refusal")
                    {
                        RollBack(messages, startCount);
                        return new AssistantReply("Bu isteğe yanıt veremiyorum.", actions, changed);
                    }

                    // Yanıtı olduğu gibi geçmişe ekle (düşünme blokları dahil).
                    messages.Add(new BetaAssistantMessageParam
                    {
                        Content = response.Content.Select(b => new BetaContentBlockParam(b.Json)).ToList()
                    });

                    var toolUses = new List<BetaToolUseBlock>();
                    var text = new List<string>();
                    foreach (BetaContentBlock block in response.Content)
                    {
                        if (block.TryPickToolUse(out BetaToolUseBlock? use))
                            toolUses.Add(use);
                        else if (block.TryPickText(out BetaTextBlock? t))
                            text.Add(t.Text);
                    }

                    if (stop == "max_tokens" && toolUses.Count > 0)
                        throw new AiUnavailableException("Asistanın yanıtı yarıda kesildi, lütfen tekrar deneyin.");

                    if (stop != "tool_use" || toolUses.Count == 0)
                        return new AssistantReply(string.Join("\n", text).Trim(), actions, changed);

                    // Her tool_use için bir tool_result; hepsi tek kullanıcı mesajında gönderilir.
                    var results = new List<BetaContentBlockParam>();
                    foreach (BetaToolUseBlock use in toolUses)
                    {
                        ToolOutcome outcome = RunTool(available, use);
                        if (outcome.DataChanged)
                        {
                            changed = true;
                            actions.Add(outcome.Content);
                        }
                        results.Add(new BetaToolResultBlockParam
                        {
                            ToolUseID = use.ID,
                            Content = outcome.Content,
                            IsError = outcome.IsError
                        });
                    }
                    messages.Add(new BetaUserMessageParam { Content = results });
                }

                throw new AiUnavailableException("Asistan isteği tamamlayamadı (çok fazla adım). Lütfen isteği sadeleştirin.");
            }
            catch (AiUnavailableException)
            {
                RollBack(messages, startCount);
                throw;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                RollBack(messages, startCount);
                throw;
            }
            catch (Exception ex)
            {
                RollBack(messages, startCount);
                throw new AiUnavailableException(Describe(ex), ex);
            }
        }

        private static ToolOutcome RunTool(Dictionary<string, AssistantTool> available, BetaToolUseBlock use)
        {
            if (!available.TryGetValue(use.Name, out AssistantTool? tool))
                return ToolOutcome.Error($"Bilinmeyen araç: {use.Name}");

            try
            {
                return tool.Execute(use.Input);
            }
            catch (Exception ex)
            {
                return ToolOutcome.Error($"İşlem başarısız: {ex.Message}");
            }
        }

        private static BetaToolUnion ToDefinition(AssistantTool tool) => new BetaTool
        {
            Name = tool.Name,
            Description = tool.Description,
            InputSchema = new InputSchema
            {
                Properties = tool.Parameters.ToDictionary(p => p.Key, p => JsonSerializer.SerializeToElement(p.Value)),
                Required = tool.Required.ToList()
            }
        };

        /// <summary>Başarısız bir istekte geçmişi istek öncesine döndürür; yarım konuşma kalmaz.</summary>
        private static void RollBack(List<BetaMessageParam> messages, int count)
        {
            if (messages.Count > count)
                messages.RemoveRange(count, messages.Count - count);
        }

        /// <summary>SDK hatalarını kullanıcıya gösterilecek Türkçe mesaja çevirir.</summary>
        private static string Describe(Exception ex) => ex switch
        {
            AnthropicUnauthorizedException when !HasApiKey() =>
                "Claude API anahtarı bulunamadı. ANTHROPIC_API_KEY ortam değişkenini ayarlayıp uygulamayı yeniden başlatın.",
            AnthropicUnauthorizedException =>
                "API anahtarı geçersiz. ANTHROPIC_API_KEY ortam değişkenini kontrol edin.",
            AnthropicForbiddenException =>
                "Bu API anahtarının Claude modeline erişim izni yok.",
            AnthropicRateLimitException =>
                "Çok fazla istek gönderildi. Birkaç saniye bekleyip tekrar deneyin.",
            AnthropicOverloadedException or Anthropic5xxException =>
                "Claude servisi şu an yanıt veremiyor. Biraz sonra tekrar deneyin.",
            AnthropicBadRequestException bad when bad.Message.Contains("credit", StringComparison.OrdinalIgnoreCase) =>
                "Anthropic hesabında yeterli kredi yok.",
            AnthropicBadRequestException bad =>
                $"İstek reddedildi: {bad.Message}",
            AnthropicIOException or System.Net.Http.HttpRequestException =>
                "İnternet bağlantısı kurulamadı. Bağlantınızı kontrol edin.",
            TaskCanceledException =>
                "Claude servisi zaman aşımına uğradı. Tekrar deneyin.",
            AnthropicServiceException service =>
                $"Claude servisi hata verdi: {service.Message}",
            _ when IsMissingCredential(ex) =>
                "Claude API anahtarı bulunamadı. ANTHROPIC_API_KEY ortam değişkenini ayarlayıp uygulamayı yeniden başlatın.",
            _ => $"Beklenmeyen hata: {ex.Message}"
        };

        private static bool IsMissingCredential(Exception ex) =>
            ex.Message.Contains("api key", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("apikey", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("credential", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("authentication", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// İstemciyi ilk istekte oluşturur. Anahtar önce sürecin, sonra kullanıcının ortam değişkeninden
        /// okunur (Visual Studio anahtar ayarlanmadan önce açıldıysa süreçte görünmeyebilir).
        /// Anahtar yoksa SDK'nın varsayılan kimlik bilgisi zinciri denenir.
        /// </summary>
        private static AnthropicClient CreateClient()
        {
            string? key = ReadApiKey();
            return key is null ? new AnthropicClient() : new AnthropicClient { ApiKey = key };
        }

        private static string? ReadApiKey()
        {
            string? key = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");
            if (string.IsNullOrWhiteSpace(key))
                key = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY", EnvironmentVariableTarget.User);
            return string.IsNullOrWhiteSpace(key) ? null : key.Trim();
        }

        /// <summary>Anahtar tanımlı mı (değeri gösterilmez, yalnızca varlığına bakılır).</summary>
        public static bool HasApiKey() => ReadApiKey() is not null;
    }
}
