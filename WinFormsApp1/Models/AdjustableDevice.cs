namespace WinFormsApp1.Models
{
    /// <summary>Değeri ayarlanabilen cihazların ortak soyut atası.</summary>
    public abstract class AdjustableDevice : Device, IAdjustable
    {
        public int Value { get; protected set; }

        public abstract int MinValue { get; }
        public abstract int MaxValue { get; }
        public abstract string Unit { get; }

        /// <summary>Yeni cihaz oluşturulduğunda kullanılacak değer.</summary>
        public abstract int DefaultValue { get; }

        protected AdjustableDevice()
        {
            Value = DefaultValue;
        }

        public virtual void SetValue(int value)
        {
            if (value < MinValue || value > MaxValue)
                throw new ValidationException(
                    $"{Type.DisplayName()} için değer {MinValue}-{MaxValue} {Unit} aralığında olmalıdır.");
            Value = value;
        }

        public string ValueText => Unit == "%" ? $"%{Value}" : $"{Value} {Unit}";

        public override string StatusText => IsActive ? $"Açık - {ValueText}" : "Kapalı";
    }
}
