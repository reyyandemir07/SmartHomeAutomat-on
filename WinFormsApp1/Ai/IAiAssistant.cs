namespace WinFormsApp1.Ai
{
    /// <summary>Asistanın bir isteğe verdiği yanıt.</summary>
    /// <param name="Text">Kullanıcıya gösterilecek metin.</param>
    /// <param name="Actions">Bu istekte çalıştırılan cihaz komutlarının özeti.</param>
    /// <param name="DataChanged">Cihazlarda değişiklik yapıldıysa true (ana ekran yenilenmeli).</param>
    public record AssistantReply(string Text, IReadOnlyList<string> Actions, bool DataChanged);

    /// <summary>Yapay zekâ servisine erişilemediğinde kullanıcıya gösterilecek anlaşılır hata.</summary>
    public class AiUnavailableException : Exception
    {
        public AiUnavailableException(string message, Exception? inner = null) : base(message, inner) { }
    }

    /// <summary>
    /// Doğal dil asistanı. Arayüz bu soyutlamaya bağlıdır; Gemini ve Claude dışında bir servise
    /// geçmek veya test için sahte bir asistan kullanmak gerekirse yalnızca yeni bir sınıf yazılır.
    /// </summary>
    public interface IAiAssistant
    {
        /// <summary>Asistan kullanıma hazır değilse (ör. anahtar yok) gösterilecek uyarı; hazırsa null.</summary>
        string? SetupWarning => null;

        /// <summary>Kullanıcının mesajını işler; gerekirse cihaz komutlarını çalıştırır.</summary>
        Task<AssistantReply> AskAsync(string message, CancellationToken cancellationToken = default);

        /// <summary>Cihazların anlık durumuna göre enerji tasarrufu önerileri üretir (cihazları değiştirmez).</summary>
        Task<AssistantReply> GetEnergyAdviceAsync(CancellationToken cancellationToken = default);

        /// <summary>Sohbet geçmişini temizler.</summary>
        void Reset();
    }
}
