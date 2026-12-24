using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using WinFormsApp1.Services;

namespace WinFormsApp1.Ai
{
    /// <summary>
    /// Google Gemini API (generateContent, function calling) ile çalışan asistan.
    /// Ücretsiz katmanda kredi kartı gerekmez. Anahtar GEMINI_API_KEY ortam değişkeninden okunur.
    /// </summary>
    public class GeminiAssistant : AssistantBase<JsonElement>
    {
        private const string Model = "gemini-3.6-flash";
        private const string Endpoint =
            "https://generativelanguage.googleapis.com/v1beta/models/" + Model + ":generateContent";

        private static readonly IReadOnlyDictionary<string, JsonElement> NoInput = new Dictionary<string, JsonElement>();

        private readonly HttpClient _http;

        /// <param name="handler">Testlerde sahte bir sunucu kullanmak için; normalde verilmez.</param>
        public GeminiAssistant(DeviceService devices, ActivityLogService? log = null, HttpMessageHandler? handler = null)
            : base(devices, log)
        {
            _http = handler is null ? new HttpClient() : new HttpClient(handler);
        }

        public override string? SetupWarning => ApiKeys.Exists(ApiKeys.Gemini) ? null : MissingKeyMessage;

        private const string MissingKeyMessage =
            "Gemini API anahtarı bulunamadı. GEMINI_API_KEY ortam değişkenini ayarlayıp uygulamayı yeniden " +
            "başlatın (adımlar README'de).";

        protected override async Task<ModelTurn<JsonElement>> SendAsync(IReadOnlyList<JsonElement> messages,
            IReadOnlyCollection<AssistantTool> tools, CancellationToken cancellationToken)
        {
            string key = ApiKeys.Read(ApiKeys.Gemini) ?? throw new AiUnavailableException(MissingKeyMessage);

            // Anahtar adrese değil başlığa yazılır; böylece adres kayıtlarına düşmez.
            using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint);
            request.Headers.TryAddWithoutValidation("x-goog-api-key", key);
            request.Content = JsonContent.Create(new
            {
                systemInstruction = new { parts = new[] { new { text = SystemPrompt } } },
                contents = messages,
                tools = new[] { new { functionDeclarations = tools.Select(ToDeclaration).ToList() } }
            });

            using HttpResponseMessage response = await _http.SendAsync(request, cancellationToken);
            string body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
                throw new AiUnavailableException(DescribeStatus(response.StatusCode, ReadErrorMessage(body)));

            using JsonDocument document = JsonDocument.Parse(body);
            return ReadTurn(document.RootElement);
        }

        private static ModelTurn<JsonElement> ReadTurn(JsonElement root)
        {
            if (!root.TryGetProperty("candidates", out JsonElement candidates) || candidates.GetArrayLength() == 0)
                throw new AiRefusedException(); // istek promptFeedback.blockReason ile engellendi

            JsonElement candidate = candidates[0];
            string finish = candidate.TryGetProperty("finishReason", out JsonElement f) ? f.GetString() ?? "" : "";
            switch (finish)
            {
                case "" or "STOP":
                    break;
                case "SAFETY" or "PROHIBITED_CONTENT" or "BLOCKLIST" or "SPII" or "RECITATION":
                    throw new AiRefusedException();
                default:
                    // Yarıda kesilen veya bozuk bir yanıttaki araç çağrıları çalıştırılmaz.
                    throw new AiUnavailableException("Asistanın yanıtı tamamlanamadı, lütfen tekrar deneyin.");
            }

            if (!candidate.TryGetProperty("content", out JsonElement content)
                || !content.TryGetProperty("parts", out JsonElement parts))
                throw new AiUnavailableException("Asistan boş yanıt döndürdü, lütfen tekrar deneyin.");

            var text = new List<string>();
            var calls = new List<ToolCall>();
            foreach (JsonElement part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("functionCall", out JsonElement call))
                {
                    calls.Add(new ToolCall(
                        call.TryGetProperty("id", out JsonElement id) ? id.GetString() : null,
                        call.GetProperty("name").GetString() ?? "",
                        call.TryGetProperty("args", out JsonElement args) && args.ValueKind == JsonValueKind.Object
                            ? args.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.Clone())
                            : NoInput));
                }
                else if (part.TryGetProperty("text", out JsonElement t)
                         && !(part.TryGetProperty("thought", out JsonElement thought) && thought.ValueKind == JsonValueKind.True))
                {
                    text.Add(t.GetString() ?? "");
                }
            }

            // İçerik değiştirilmeden geçmişe eklenir: thoughtSignature alanları sonraki istekte aynen geri gitmeli.
            return new ModelTurn<JsonElement>(content.Clone(), string.Concat(text).Trim(), calls);
        }

        protected override JsonElement CreateUserMessage(string text) =>
            JsonSerializer.SerializeToElement(new { role = "user", parts = new[] { new { text } } });

        protected override JsonElement CreateToolResultMessage(IReadOnlyList<(ToolCall Call, ToolOutcome Outcome)> results) =>
            JsonSerializer.SerializeToElement(new
            {
                role = "user",
                parts = results.Select(r =>
                {
                    var functionResponse = new Dictionary<string, object>
                    {
                        ["name"] = r.Call.Name,
                        ["response"] = new Dictionary<string, string>
                        {
                            [r.Outcome.IsError ? "error" : "result"] = r.Outcome.Content
                        }
                    };
                    if (r.Call.Id is not null)
                        functionResponse["id"] = r.Call.Id;
                    return new { functionResponse };
                }).ToList()
            });

        private static Dictionary<string, object> ToDeclaration(AssistantTool tool)
        {
            var declaration = new Dictionary<string, object>
            {
                ["name"] = tool.Name,
                ["description"] = tool.Description
            };
            if (tool.Parameters.Count > 0)
                declaration["parametersJsonSchema"] = new
                {
                    type = "object",
                    properties = tool.Parameters,
                    required = tool.Required
                };
            return declaration;
        }

        private static string ReadErrorMessage(string body)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(body);
                return document.RootElement.GetProperty("error").GetProperty("message").GetString() ?? "";
            }
            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
            {
                return "";
            }
        }

        private static string DescribeStatus(HttpStatusCode status, string message)
        {
            bool Mentions(string value) => message.Contains(value, StringComparison.OrdinalIgnoreCase);

            return (int)status switch
            {
                401 => "Gemini API anahtarı geçersiz. GEMINI_API_KEY ortam değişkenini kontrol edin.",
                400 when Mentions("API key") =>
                    "Gemini API anahtarı geçersiz. GEMINI_API_KEY ortam değişkenini kontrol edin.",
                400 when Mentions("location") => "Gemini API bulunduğunuz bölgede kullanılamıyor.",
                403 => $"Bu anahtarın Gemini API'ye erişim izni yok. {message}".Trim(),
                404 => $"Gemini modeli ({Model}) bulunamadı.",
                429 => "Gemini ücretsiz kullanım sınırına ulaşıldı. Bir dakika bekleyip tekrar deneyin; " +
                       "sorun sürerse günlük sınır dolmuş olabilir.",
                >= 500 => "Gemini servisi şu an yanıt veremiyor. Biraz sonra tekrar deneyin.",
                _ => $"Gemini isteği reddetti: {message}"
            };
        }

        protected override string Describe(Exception ex) => ex switch
        {
            HttpRequestException => "İnternet bağlantısı kurulamadı. Bağlantınızı kontrol edin.",
            OperationCanceledException => "Gemini servisi zaman aşımına uğradı. Tekrar deneyin.",
            JsonException => "Gemini servisinden beklenmeyen bir yanıt geldi. Tekrar deneyin.",
            _ => $"Beklenmeyen hata: {ex.Message}"
        };
    }
}
