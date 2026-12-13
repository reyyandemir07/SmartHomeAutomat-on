namespace WinFormsApp1.Models
{
    /// <summary>Veritabanında ayırıcı (discriminator) olarak da kullanılır.</summary>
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

    public static class DeviceTypeExtensions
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
    }
}
