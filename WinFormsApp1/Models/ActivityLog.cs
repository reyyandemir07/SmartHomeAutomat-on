namespace WinFormsApp1.Models
{
    /// <summary>Günlük kaydının türü; ekranda filtrelemek için kullanılır.</summary>
    public enum ActivityCategory
    {
        Login,
        Device,
        Scene,
        Assistant,
        Management
    }

    public static class ActivityCategoryExtensions
    {
        public static string DisplayName(this ActivityCategory category) => category switch
        {
            ActivityCategory.Login => "Giriş",
            ActivityCategory.Device => "Cihaz",
            ActivityCategory.Scene => "Senaryo",
            ActivityCategory.Assistant => "Asistan",
            ActivityCategory.Management => "Yönetim",
            _ => category.ToString()
        };
    }

    /// <summary>Kim, ne zaman, ne yaptı: cihaz işlemleri, girişler, senaryolar ve yönetim işlemleri.</summary>
    public class ActivityLog : EntityBase
    {
        public const int MaxMessageLength = 500;

        private string _message = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.Now;

        /// <summary>İşlemi yapan kullanıcı (başarısız girişte denenen ad).</summary>
        public string Username { get; set; } = string.Empty;

        public ActivityCategory Category { get; set; }

        public string Message
        {
            get => _message;
            set
            {
                string text = value?.Trim() ?? string.Empty;
                // Günlük yazımı asıl işlemi bozmamalı: uzun metin hata yerine kısaltılır.
                _message = text.Length > MaxMessageLength ? text[..(MaxMessageLength - 1)] + "…" : text;
            }
        }
    }
}
