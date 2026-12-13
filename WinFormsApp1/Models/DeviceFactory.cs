namespace WinFormsApp1.Models
{
    /// <summary>Cihaz türüne göre doğru alt sınıfın nesnesini üretir (fabrika deseni).</summary>
    public static class DeviceFactory
    {
        private static readonly Dictionary<DeviceType, Func<Device>> Creators = new()
        {
            [DeviceType.Light] = () => new Light(),
            [DeviceType.Thermostat] = () => new Thermostat(),
            [DeviceType.Plug] = () => new SmartPlug(),
            [DeviceType.Curtain] = () => new Curtain(),
            [DeviceType.Camera] = () => new Camera(),
            [DeviceType.DoorLock] = () => new DoorLock(),
            [DeviceType.Tv] = () => new Television()
        };

        public static IReadOnlyCollection<DeviceType> SupportedTypes => Creators.Keys;

        public static Device Create(DeviceType type, string name, int roomId)
        {
            if (!Creators.TryGetValue(type, out Func<Device>? create))
                throw new ValidationException($"Desteklenmeyen cihaz türü: {type}");

            Device device = create();
            device.DeviceName = name;
            device.RoomId = roomId;
            return device;
        }
    }
}
