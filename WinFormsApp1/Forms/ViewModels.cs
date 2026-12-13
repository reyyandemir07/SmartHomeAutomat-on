using WinFormsApp1.Models;

namespace WinFormsApp1.Forms
{
    /// <summary>Oda listesindeki bir satır. Id = 0 "Tüm Odalar" anlamına gelir.</summary>
    public class RoomRow
    {
        public int Id { get; init; }
        public string RoomName { get; init; } = string.Empty;
        public string Floor { get; init; } = string.Empty;
        public int DeviceCount { get; init; }
        public int ActiveCount { get; init; }

        public bool IsAllRooms => Id == 0;

        public static RoomRow FromRoom(Room room) => new()
        {
            Id = room.Id,
            RoomName = room.RoomName,
            Floor = room.Floor,
            DeviceCount = room.Devices.Count,
            ActiveCount = room.Devices.Count(d => d.IsActive)
        };

        public static RoomRow AllRooms(IEnumerable<Room> rooms) => new()
        {
            Id = 0,
            RoomName = "Tüm Odalar",
            Floor = string.Empty,
            DeviceCount = rooms.Sum(r => r.Devices.Count),
            ActiveCount = rooms.Sum(r => r.Devices.Count(d => d.IsActive))
        };
    }

    /// <summary>
    /// Cihaz tablosundaki bir satır. Değerleri çok biçimli <see cref="Device"/> nesnesinden alır;
    /// IsOn ve Value tablodan düzenlenebilir.
    /// </summary>
    public class DeviceRow
    {
        public int Id { get; private set; }
        public string DeviceName { get; private set; } = string.Empty;
        public string TypeName { get; private set; } = string.Empty;
        public DeviceType Type { get; private set; }
        public string RoomName { get; private set; } = string.Empty;
        public int RoomId { get; private set; }
        public bool IsOn { get; set; }
        public int? Value { get; set; }
        public string StatusText { get; private set; } = string.Empty;
        public double PowerWatts { get; private set; }

        public bool IsAdjustable { get; private set; }
        public int MinValue { get; private set; }
        public int MaxValue { get; private set; }
        public string Unit { get; private set; } = string.Empty;

        public static DeviceRow FromDevice(Device device)
        {
            var row = new DeviceRow();
            row.Apply(device);
            return row;
        }

        /// <summary>Servisten dönen güncel cihaz bilgisini satıra yansıtır.</summary>
        public void Apply(Device device)
        {
            Id = device.Id;
            DeviceName = device.DeviceName;
            Type = device.Type;
            TypeName = device.Type.DisplayName();
            RoomName = device.Room?.RoomName ?? RoomName;
            RoomId = device.RoomId;
            IsOn = device.IsActive;
            StatusText = device.StatusText;
            PowerWatts = Math.Round(device.EstimatedPowerWatts, 1);

            if (device is IAdjustable adjustable)
            {
                IsAdjustable = true;
                Value = adjustable.Value;
                MinValue = adjustable.MinValue;
                MaxValue = adjustable.MaxValue;
                Unit = adjustable.Unit;
            }
            else
            {
                IsAdjustable = false;
                Value = null;
            }
        }
    }
}
