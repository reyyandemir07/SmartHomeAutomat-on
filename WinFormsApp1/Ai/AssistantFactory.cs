using WinFormsApp1.Services;

namespace WinFormsApp1.Ai
{
    /// <summary>Hangi API anahtarı tanımlıysa ona uygun asistanı üretir.</summary>
    public static class AssistantFactory
    {
        /// <summary>
        /// Gemini anahtarı varsa Gemini, yoksa Claude anahtarı varsa Claude kullanılır.
        /// Hiçbiri yoksa Gemini döner ve asistan anahtarın nasıl ayarlanacağını söyler.
        /// </summary>
        public static IAiAssistant Create(DeviceService devices, ActivityLogService? log = null)
        {
            if (!ApiKeys.Exists(ApiKeys.Gemini) && ApiKeys.Exists(ApiKeys.Anthropic))
                return new ClaudeAssistant(devices, log);

            return new GeminiAssistant(devices, log);
        }
    }
}
