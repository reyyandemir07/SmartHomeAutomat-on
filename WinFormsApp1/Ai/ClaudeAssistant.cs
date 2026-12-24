using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using WinFormsApp1.Services;

namespace WinFormsApp1.Ai
{
    /// <summary>
    /// Anthropic Claude API (Messages API, tool use) ile çalışan asistan.
    /// Kimlik bilgisi koda yazılmaz: ANTHROPIC_API_KEY ortam değişkeninden (yoksa SDK'nın
    /// kendi kimlik bilgisi zincirinden) okunur.
    /// </summary>
    public class ClaudeAssistant : AssistantBase<BetaMessageParam>
    {
        private const string Model = "claude-opus-5-5";

        private AnthropicClient? _client;

        public ClaudeAssistant(DeviceService devices, ActivityLogService? log = null) : base(devices, log) { }

        public override string? SetupWarning => ApiKeys.Exists(ApiKeys.Anthropic)
            ? null
            : "Claude API anahtarı bulunamadı. ANTHROPIC_API_KEY ortam değişkenini ayarlayın (adımlar README'de).";

        protected override async Task<ModelTurn<BetaMessageParam>> SendAsync(IReadOnlyList<BetaMessageParam> messages,
            IReadOnlyCollection<AssistantTool> tools, CancellationToken cancellationToken)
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
                Tools = tools.Select(ToDefinition).ToList(),
                Messages = messages.ToList()
            }, cancellationToken);

            string stop = response.StopReason?.Raw() ?? string.Empty;
            if (stop == "refusal")
                throw new AiRefusedException();

            var calls = new List<ToolCall>();
            var text = new List<string>();
            foreach (BetaContentBlock block in response.Content)
            {
                if (block.TryPickToolUse(out BetaToolUseBlock? use))
                    calls.Add(new ToolCall(use.ID, use.Name, use.Input));
                else if (block.TryPickText(out BetaTextBlock? t))
                    text.Add(t.Text);
            }

            // Yarıda kesilen bir yanıttaki araç çağrıları eksik olabilir; çalıştırılmaz.
            if (stop == "max_tokens" && calls.Count > 0)
                throw new AiUnavailableException("Asistanın yanıtı yarıda kesildi, lütfen tekrar deneyin.");

            // Yanıt olduğu gibi geçmişe eklenir (düşünme blokları dahil).
            BetaMessageParam message = new BetaAssistantMessageParam
            {
                Content = response.Content.Select(b => new BetaContentBlockParam(b.Json)).ToList()
            };
            return new ModelTurn<BetaMessageParam>(message, string.Join("\n", text).Trim(), calls);
        }

        protected override BetaMessageParam CreateUserMessage(string text) =>
            new BetaUserMessageParam { Content = text };

        protected override BetaMessageParam CreateToolResultMessage(IReadOnlyList<(ToolCall Call, ToolOutcome Outcome)> results)
        {
            // Her tool_use için bir tool_result; hepsi tek kullanıcı mesajında gönderilir.
            var blocks = new List<BetaContentBlockParam>();
            foreach ((ToolCall call, ToolOutcome outcome) in results)
            {
                blocks.Add(new BetaToolResultBlockParam
                {
                    ToolUseID = call.Id ?? string.Empty,
                    Content = outcome.Content,
                    IsError = outcome.IsError
                });
            }
            return new BetaUserMessageParam { Content = blocks };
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

        /// <summary>SDK hatalarını kullanıcıya gösterilecek Türkçe mesaja çevirir.</summary>
        protected override string Describe(Exception ex) => ex switch
        {
            AnthropicUnauthorizedException when !ApiKeys.Exists(ApiKeys.Anthropic) =>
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
            OperationCanceledException =>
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

        /// <summary>İstemciyi ilk istekte oluşturur. Anahtar yoksa SDK'nın varsayılan kimlik bilgisi zinciri denenir.</summary>
        private static AnthropicClient CreateClient()
        {
            string? key = ApiKeys.Read(ApiKeys.Anthropic);
            return key is null ? new AnthropicClient() : new AnthropicClient { ApiKey = key };
        }
    }
}
