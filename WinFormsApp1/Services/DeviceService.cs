using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1.Services
{
    public class DeviceService : ServiceBase
    {
        public DeviceService(Func<SmartHomeDbContext> dbFactory) : base(dbFactory) { }

        public List<Device> GetAll() => Execute(db =>
            db.Devices.AsNoTracking()
                .Include(d => d.Room)
                .OrderBy(d => d.Room!.RoomName).ThenBy(d => d.DeviceName)
                .ToList());

        public List<Device> GetByRoom(int roomId) => Execute(db =>
            db.Devices.AsNoTracking()
                .Where(d => d.RoomId == roomId)
                .OrderBy(d => d.DeviceName)
                .ToList());

        public Device Add(DeviceType type, string name, int roomId, int? value = null)
        {
            RequireAdmin();
            Device device = DeviceFactory.Create(type, name, roomId);
            if (value.HasValue && device is IAdjustable adjustable)
                adjustable.SetValue(value.Value);

            return Execute(db =>
            {
                if (!db.Rooms.Any(r => r.Id == roomId))
                    throw new ValidationException("Seçilen oda bulunamadı.");

                var repo = new Repository<Device>(db);
                repo.Add(device);
                Log(db, ActivityCategory.Management, $"Cihaz eklendi: {device.DeviceName} ({device.Type.DisplayName()})");
                repo.SaveChanges();
                return device;
            });
        }

        /// <summary>Cihazın adını ve odasını değiştirir (türü değiştirilemez; silip yeniden eklenir).</summary>
        public void Update(int deviceId, string name, int roomId)
        {
            RequireAdmin();
            Execute(db =>
            {
                if (!db.Rooms.Any(r => r.Id == roomId))
                    throw new ValidationException("Seçilen oda bulunamadı.");

                var repo = new Repository<Device>(db);
                Device device = repo.GetById(deviceId) ?? throw new ValidationException("Cihaz bulunamadı.");
                device.DeviceName = name;
                device.RoomId = roomId;
                Log(db, ActivityCategory.Management, $"Cihaz güncellendi: {device.DeviceName}");
                repo.SaveChanges();
            });
        }

        public void Delete(int deviceId)
        {
            RequireAdmin();
            Execute(db =>
            {
                var repo = new Repository<Device>(db);
                Device device = repo.GetById(deviceId) ?? throw new ValidationException("Cihaz bulunamadı.");
                repo.Delete(device);
                Log(db, ActivityCategory.Management, $"Cihaz silindi: {device.DeviceName}");
                repo.SaveChanges();
            });
        }

        /// <summary>Cihazı açar veya kapatır; güncel hâlini döndürür.</summary>
        public Device SetPower(int deviceId, bool on) => Modify(deviceId, d =>
        {
            if (on) d.TurnOn();
            else d.TurnOff();
        });

        /// <summary>
        /// Ayarlanabilir cihazın değerini değiştirir; aralık dışıysa ValidationException.
        /// <paramref name="turnOn"/> verilirse cihaz aynı işlemde açılır (günlüğe tek kayıt düşer).
        /// </summary>
        public Device SetValue(int deviceId, int value, bool turnOn = false) => Modify(deviceId, d =>
        {
            if (d is not IAdjustable adjustable)
                throw new ValidationException($"{d.DeviceName} ayarlanabilir bir cihaz değil.");
            adjustable.SetValue(value);
            if (turnOn)
                d.TurnOn();
        });

        /// <summary>Evdeki tüm cihazların anlık toplam tahmini tüketimi (watt).</summary>
        public double GetTotalPowerWatts() => GetAll().Sum(d => d.EstimatedPowerWatts);

        private Device Modify(int deviceId, Action<Device> change) => Execute(db =>
        {
            var repo = new Repository<Device>(db);
            Device device = repo.GetById(deviceId) ?? throw new ValidationException("Cihaz bulunamadı.");
            change(device);
            Log(db, ActivityCategory.Device, $"{device.DeviceName} → {device.StatusText}");
            repo.SaveChanges();
            return device;
        });
    }
}
