namespace WinFormsApp1.Models
{
    /// <summary>
    /// Tüm akıllı cihazların soyut atası. Her cihaz türü bu sınıftan türer ve
    /// durum metnini, güç tüketimini ve aç/kapat davranışını kendine göre belirler (çok biçimlilik).
    /// Veritabanında tek tabloda (TPH) <see cref="DeviceType"/> sütunuyla ayrılır.
    /// </summary>
    public abstract class Device : EntityBase
    {
        private string _deviceName = string.Empty;

        public string DeviceName
        {
            get => _deviceName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ValidationException("Cihaz adı boş olamaz.");
                if (value.Trim().Length > 100)
                    throw new ValidationException("Cihaz adı en fazla 100 karakter olabilir.");
                _deviceName = value.Trim();
            }
        }

        public bool IsActive { get; protected set; }

        public int RoomId { get; set; }
        public virtual Room? Room { get; set; }

        /// <summary>Cihazın türü; her alt sınıf kendi türünü döndürür.</summary>
        public abstract DeviceType Type { get; }

        /// <summary>Çalışırken yaklaşık güç tüketimi (watt). Kapalıyken 0.</summary>
        public abstract double EstimatedPowerWatts { get; }

        /// <summary>Kullanıcıya gösterilecek durum, örn. "Açık - %80".</summary>
        public virtual string StatusText => IsActive ? "Açık" : "Kapalı";

        public virtual void TurnOn() => IsActive = true;

        public virtual void TurnOff() => IsActive = false;

        public void Toggle()
        {
            if (IsActive) TurnOff();
            else TurnOn();
        }

        public override string ToString() => $"{DeviceName} ({Type.DisplayName()})";
    }
}
