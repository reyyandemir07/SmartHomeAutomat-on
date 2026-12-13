using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Models;
using WinFormsApp1.Security;

namespace WinFormsApp1.Data
{
    public static class DbSeeder
    {
        public const string DefaultAdminUsername = "admin";
        public const string DefaultAdminPassword = "admin123";

        /// <summary>Bekleyen migration'ları uygular ve veritabanı boşsa örnek veri ekler.</summary>
        public static void Initialize(SmartHomeDbContext db)
        {
            db.Database.Migrate();

            if (!db.Users.Any())
            {
                db.Users.Add(new User
                {
                    Username = DefaultAdminUsername,
                    PasswordHash = PasswordHasher.Hash(DefaultAdminPassword),
                    Role = UserRole.Admin
                });
            }

            if (!db.Rooms.Any())
            {
                db.Rooms.AddRange(
                    CreateRoom("Salon", "Zemin Kat",
                        Make(DeviceType.Light, "Tavan Lambası", value: 80),
                        Make(DeviceType.Thermostat, "Klima", value: 22),
                        Make(DeviceType.Tv, "Televizyon"),
                        Make(DeviceType.Curtain, "Perde", value: 100)),
                    CreateRoom("Mutfak", "Zemin Kat",
                        Make(DeviceType.Light, "Mutfak Lambası"),
                        Make(DeviceType.Plug, "Kahve Makinesi Prizi")),
                    CreateRoom("Yatak Odası", "1. Kat",
                        Make(DeviceType.Light, "Gece Lambası", value: 30),
                        Make(DeviceType.Thermostat, "Termostat", value: 20)),
                    CreateRoom("Giriş", "Zemin Kat",
                        Make(DeviceType.DoorLock, "Kapı Kilidi", on: true),
                        Make(DeviceType.Camera, "Güvenlik Kamerası", on: true)));
            }

            db.SaveChanges();
        }

        private static Room CreateRoom(string name, string floor, params Device[] devices)
        {
            var room = new Room { RoomName = name, Floor = floor };
            foreach (Device d in devices)
                room.Devices.Add(d);
            return room;
        }

        private static Device Make(DeviceType type, string name, int? value = null, bool on = false)
        {
            // Oda henüz kaydedilmediği için RoomId'yi EF ilişki üzerinden dolduracak.
            Device device = DeviceFactory.Create(type, name, roomId: 0);
            if (value.HasValue && device is IAdjustable adjustable)
                adjustable.SetValue(value.Value);
            if (on)
                device.TurnOn();
            return device;
        }
    }
}
