namespace WinFormsApp1.Models
{
    /// <summary>
    /// Tek tıkla birden çok cihazı ayarlayan senaryo ("Evden Çıkış", "Gece Modu" gibi).
    /// Her senaryo, cihaz başına bir <see cref="SceneAction"/> içerir.
    /// </summary>
    public class Scene : EntityBase
    {
        private string _name = string.Empty;
        private string _description = string.Empty;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ValidationException("Senaryo adı boş olamaz.");
                if (value.Trim().Length > 100)
                    throw new ValidationException("Senaryo adı en fazla 100 karakter olabilir.");
                _name = value.Trim();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                string text = value?.Trim() ?? string.Empty;
                if (text.Length > 250)
                    throw new ValidationException("Açıklama en fazla 250 karakter olabilir.");
                _description = text;
            }
        }

        public virtual ICollection<SceneAction> Actions { get; set; } = new List<SceneAction>();

        public override string ToString() => Name;
    }

    /// <summary>Senaryo çalışınca bir cihaza uygulanacak işlem: aç/kapat ve isteğe bağlı değer.</summary>
    public class SceneAction : EntityBase
    {
        public int SceneId { get; set; }
        public virtual Scene? Scene { get; set; }

        public int DeviceId { get; set; }
        public virtual Device? Device { get; set; }

        /// <summary>true: cihaz açılır, false: kapatılır.</summary>
        public bool TurnOn { get; set; }

        /// <summary>Ayarlanabilir cihazlar için hedef değer; boşsa değer değişmez.</summary>
        public int? Value { get; set; }

        /// <summary>
        /// İşlemi cihaza uygular. Değer, cihazın kendi aralık kontrolünden geçer
        /// (aralık dışıysa ValidationException). Cihazın türüne göre davranış çok biçimlidir.
        /// </summary>
        public void ApplyTo(Device device)
        {
            if (TurnOn && Value.HasValue && device is IAdjustable adjustable)
                adjustable.SetValue(Value.Value);

            if (TurnOn)
                device.TurnOn();
            else
                device.TurnOff();
        }

        /// <summary>Kullanıcıya gösterilecek kısa açıklama, ör. "Tavan Lambası → Açık %40".</summary>
        public string Describe()
        {
            string name = Device?.DeviceName ?? $"Cihaz #{DeviceId}";
            if (!TurnOn)
                return $"{name} → Kapat";
            string unit = (Device as IAdjustable)?.Unit ?? string.Empty;
            return Value.HasValue && Device is IAdjustable ? $"{name} → Aç ({Value}{unit})" : $"{name} → Aç";
        }
    }
}
