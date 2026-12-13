namespace WinFormsApp1.Models
{
    public enum DeviceType
    {
        Light,
        Thermostat,
        Plug,
        Curtain,
        Camera,
        DoorLock,
        Tv
    }

    public static class DeviceTypeInfo
    {
        public static string DisplayName(this DeviceType type) => type switch
        {
            DeviceType.Light => "Lamba",
            DeviceType.Thermostat => "Termostat",
            DeviceType.Plug => "Akıllı Priz",
            DeviceType.Curtain => "Perde",
            DeviceType.Camera => "Kamera",
            DeviceType.DoorLock => "Kapı Kilidi",
            DeviceType.Tv => "Televizyon",
            _ => type.ToString()
        };

        /// <summary>Ayarlanabilir değeri olan türler için (min, max, birim); yoksa null.</summary>
        public static (int Min, int Max, string Unit)? ValueRange(this DeviceType type) => type switch
        {
            DeviceType.Light => (0, 100, "%"),
            DeviceType.Thermostat => (16, 30, "°C"),
            DeviceType.Curtain => (0, 100, "%"),
            _ => null
        };
    }
}
