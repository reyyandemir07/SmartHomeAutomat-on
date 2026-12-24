using System.Text.Json;
using WinFormsApp1.Services;

namespace WinFormsApp1.Ai
{
    /// <summary>Modelin istediği bir araç çağrısı.</summary>
    public record ToolCall(string? Id, string Name, IReadOnlyDictionary<string, JsonElement> Input);

    /// <summary>Modelin tek bir yanıtı, sağlayıcıdan bağımsız biçimde.</summary>
    /// <param name="Message">Geçmişe olduğu gibi eklenecek ham mesaj.</param>
    public record ModelTurn<TMessage>(TMessage Message, string Text, IReadOnlyList<ToolCall> ToolCalls);

    /// <summary>Model güvenlik nedeniyle yanıt vermeyi reddettiğinde fırlatılır.</summary>
    public class AiRefusedException : Exception { }

    /// <summary>
    /// Asistanların ortak atası. İstek → araç çalıştırma → sonuç döngüsü, sohbet geçmişi ve günlük
    /// burada yazılır; alt sınıflar yalnızca kendi API'leriyle nasıl konuşulacağını tanımlar
    /// (şablon metot deseni).
    /// </summary>
    /// <typeparam name="TMessage">Sağlayıcının sohbet mesajı türü.</typeparam>
    public abstract class AssistantBase<TMessage> : IAiAssistant
    {
        private const int MaxToolRounds = 8;

        protected const string SystemPrompt =
            "Sen bir akıllı ev uygulamasının asistanısın. Kullanıcıyla Türkçe, kısa ve samimi konuş. " +
            "Cihazları yalnızca sana verilen araçlarla kontrol edebilirsin. Bir cihazı değiştirmeden önce " +
            "list_devices ile doğru cihazı ve id'sini bul; birden fazla cihaz eşleşiyor ve istek belirsizse " +
            "hangisini kastettiğini sor. İşlemden sonra ne yaptığını tek cümleyle özetle. " +
            "Bir araç hata döndürürse nedenini kullanıcıya açıkla. Akıllı evle ilgisiz konularda kısaca " +
            "yardımcı olamayacağını söyle. Düz metin yaz; yıldız, diyez gibi Markdown işaretleri kullanma.";

        private const string EnergyPrompt =
            "Evdeki cihazların şu anki durumuna list_devices ile bak ve enerji tasarrufu için en fazla 5 " +
            "somut öneri yaz. Her öneride hangi cihaz olduğunu ve yaklaşık kaç watt tasarruf edileceğini belirt. " +
            "Toplam anlık tüketimi de söyle. Hiçbir cihazı değiştirme, yalnızca öneri ver.";

        private readonly IReadOnlyList<AssistantTool> _tools;
        private readonly List<TMessage> _history = new();
        private readonly ActivityLogService? _log;

        protected AssistantBase(DeviceService devices, ActivityLogService? log)
        {
            _log = log;
            _tools = new AssistantTool[]
            {
                new ListDevicesTool(devices),
                new SetDevicePowerTool(devices),
                new SetDeviceValueTool(devices)
            };
        }

        public abstract string? SetupWarning { get; }

        /// <summary>Konuşmayı modele gönderir ve yanıtını döndürür.</summary>
        protected abstract Task<ModelTurn<TMessage>> SendAsync(IReadOnlyList<TMessage> messages,
            IReadOnlyCollection<AssistantTool> tools, CancellationToken cancellationToken);

        /// <summary>Kullanıcının yazdığı metni sağlayıcının mesaj biçimine çevirir.</summary>
        protected abstract TMessage CreateUserMessage(string text);

        /// <summary>Araç sonuçlarını (çağrı sırasıyla) tek bir mesajda toplar.</summary>
        protected abstract TMessage CreateToolResultMessage(IReadOnlyList<(ToolCall Call, ToolOutcome Outcome)> results);

        /// <summary>Sağlayıcının hatasını kullanıcıya gösterilecek Türkçe mesaja çevirir.</summary>
        protected abstract string Describe(Exception ex);

        public async Task<AssistantReply> AskAsync(string message, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Mesaj boş olamaz.", nameof(message));

            AssistantReply reply = await RunAsync(_history, message.Trim(), _tools, cancellationToken);
            WriteLog($"Komut: \"{message.Trim()}\" ({reply.Actions.Count} işlem)");
            return reply;
        }

        public Task<AssistantReply> GetEnergyAdviceAsync(CancellationToken cancellationToken = default)
        {
            // Öneri ayrı bir konuşmada üretilir ve yalnızca okuma aracı verilir: cihazlar değişemez.
            List<AssistantTool> readOnly = _tools.Where(t => t is ListDevicesTool).ToList();
            return RunAsync(new List<TMessage>(), EnergyPrompt, readOnly, cancellationToken);
        }

        public void Reset() => _history.Clear();

        /// <summary>İstek → araç çalıştırma → sonuç döngüsü.</summary>
        private async Task<AssistantReply> RunAsync(List<TMessage> messages, string userText,
            IReadOnlyCollection<AssistantTool> tools, CancellationToken cancellationToken)
        {
            int startCount = messages.Count;
            messages.Add(CreateUserMessage(userText));
            var actions = new List<string>();

            try
            {
                for (int round = 0; round < MaxToolRounds; round++)
                {
                    ModelTurn<TMessage> turn = await SendAsync(messages, tools, cancellationToken);
                    messages.Add(turn.Message);

                    if (turn.ToolCalls.Count == 0)
                        return new AssistantReply(ToPlainText(turn.Text), actions, actions.Count > 0);

                    var results = new List<(ToolCall, ToolOutcome)>();
                    foreach (ToolCall call in turn.ToolCalls)
                    {
                        ToolOutcome outcome = RunTool(tools, call);
                        if (outcome.DataChanged)
                            actions.Add(outcome.Content);
                        results.Add((call, outcome));
                    }
                    messages.Add(CreateToolResultMessage(results));
                }

                throw new AiUnavailableException("Asistan isteği tamamlayamadı (çok fazla adım). Lütfen isteği sadeleştirin.");
            }
            catch (AiRefusedException)
            {
                RollBack(messages, startCount);
                return new AssistantReply("Bu isteğe yanıt veremiyorum.", actions, actions.Count > 0);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested && actions.Count == 0)
            {
                RollBack(messages, startCount);
                throw;
            }
            catch (Exception ex)
            {
                RollBack(messages, startCount);
                string reason = ex is AiUnavailableException ? ex.Message : Describe(ex);

                // Cihazlar değiştikten sonra bağlantı koparsa işlem gizlenmez: ana ekran yine yenilenir.
                if (actions.Count > 0)
                    return new AssistantReply($"İşlem yapıldı ancak yanıt tamamlanamadı. {reason}", actions, true);

                throw ex as AiUnavailableException ?? new AiUnavailableException(reason, ex);
            }
        }

        /// <summary>Pencere Markdown göstermez; model yine de kalın yazı işareti gönderirse temizlenir.</summary>
        private static string ToPlainText(string text) => text.Replace("**", string.Empty);

        private static ToolOutcome RunTool(IEnumerable<AssistantTool> available, ToolCall call)
        {
            AssistantTool? tool = available.FirstOrDefault(t => t.Name == call.Name);
            if (tool is null)
                return ToolOutcome.Error($"Bilinmeyen araç: {call.Name}");

            try
            {
                return tool.Execute(call.Input);
            }
            catch (Exception ex)
            {
                return ToolOutcome.Error($"İşlem başarısız: {ex.Message}");
            }
        }

        /// <summary>Başarısız bir istekte geçmişi istek öncesine döndürür; yarım konuşma kalmaz.</summary>
        private static void RollBack(List<TMessage> messages, int count)
        {
            if (messages.Count > count)
                messages.RemoveRange(count, messages.Count - count);
        }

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
    }
}
