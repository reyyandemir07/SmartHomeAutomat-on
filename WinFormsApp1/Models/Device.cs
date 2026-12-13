namespace WinFormsApp1.Models
{
    public class Device
    {
        public int Id { get; set; }
        public string DeviceName { get; set; } = string.Empty;
        public DeviceType DeviceType { get; set; }
        public bool IsActive { get; set; }

        /// <summary>
        /// Türe göre anlamı değişir: Lamba = parlaklık (0-100), Termostat = sıcaklık (°C),
        /// Perde = açıklık (0-100). Diğer türlerde kullanılmaz.
        /// </summary>
        public int Value { get; set; }

        public int RoomId { get; set; }
        public virtual Room? Room { get; set; }
    }
}
