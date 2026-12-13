namespace WinFormsApp1.Models
{
    // Somut cihaz sınıfları. Her biri Device'ın soyut üyelerini kendine göre uygular.

    public class Light : AdjustableDevice
    {
        public override DeviceType Type => DeviceType.Light;
        public override int MinValue => 0;
        public override int MaxValue => 100;
        public override string Unit => "%";
        public override int DefaultValue => 100;

        // 10 W'lık LED; parlaklıkla orantılı.
        public override double EstimatedPowerWatts => IsActive ? 10.0 * Value / 100 : 0;
    }

    public class Thermostat : AdjustableDevice
    {
        public override DeviceType Type => DeviceType.Thermostat;
        public override int MinValue => 16;
        public override int MaxValue => 30;
        public override string Unit => "°C";
        public override int DefaultValue => 22;

        // Hedef sıcaklık 22 °C'den uzaklaştıkça tüketim artar.
        public override double EstimatedPowerWatts => IsActive ? 800 + Math.Abs(Value - 22) * 120 : 0;
    }

    public class Curtain : AdjustableDevice
    {
        public override DeviceType Type => DeviceType.Curtain;
        public override int MinValue => 0;
        public override int MaxValue => 100;
        public override string Unit => "%";
        public override int DefaultValue => 100;

        // Motor yalnızca hareket ederken çalışır; beklemede çok az tüketir.
        public override double EstimatedPowerWatts => IsActive ? 2 : 0;

        public override string StatusText => IsActive ? $"Aktif - %{Value} açık" : "Kapalı";
    }

    public class SmartPlug : Device
    {
        public override DeviceType Type => DeviceType.Plug;
        public override double EstimatedPowerWatts => IsActive ? 60 : 0;
    }

    public class Camera : Device
    {
        public override DeviceType Type => DeviceType.Camera;
        public override double EstimatedPowerWatts => IsActive ? 5 : 0;
        public override string StatusText => IsActive ? "Kayıtta" : "Kapalı";
    }

    public class DoorLock : Device
    {
        public override DeviceType Type => DeviceType.DoorLock;
        public override double EstimatedPowerWatts => 0.5;

        // Kilit için "açık" = kilitli.
        public override string StatusText => IsActive ? "Kilitli" : "Kilit açık";
    }

    public class Television : Device
    {
        public override DeviceType Type => DeviceType.Tv;
        public override double EstimatedPowerWatts => IsActive ? 100 : 1; // beklemede 1 W
    }
}
