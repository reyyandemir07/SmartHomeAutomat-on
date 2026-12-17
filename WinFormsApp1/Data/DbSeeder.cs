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

            if (!db.Scenes.Any())
            {
                SeedScenes(db);
                db.SaveChanges();
            }
        }

        /// <summary>
        /// Örnek senaryolar. Cihazlar adlarıyla bulunur; kullanıcı bir cihazı silmiş veya adını
        /// değiştirmişse o adım atlanır.
        /// </summary>
        private static void SeedScenes(SmartHomeDbContext db)
        {
            Dictionary<string, int> ids = db.Devices
                .AsEnumerable()
                .GroupBy(d => d.DeviceName)
                .ToDictionary(g => g.Key, g => g.First().Id);

            Scene Build(string name, string description, params (string Device, bool On, int? Value)[] steps)
            {
                var scene = new Scene { Name = name, Description = description };
                foreach (var (device, on, value) in steps)
                    if (ids.TryGetValue(device, out int id))
                        scene.Actions.Add(new SceneAction { DeviceId = id, TurnOn = on, Value = value });
                return scene;
            }

            db.Scenes.AddRange(
                Build("Evden Çıkış", "Lambaları, klimayı, TV'yi ve prizi kapatır; kapıyı kilitler.",
                    ("Tavan Lambası", false, null), ("Mutfak Lambası", false, null), ("Gece Lambası", false, null),
                    ("Klima", false, null), ("Termostat", false, null), ("Televizyon", false, null),
                    ("Kahve Makinesi Prizi", false, null), ("Kapı Kilidi", true, null), ("Güvenlik Kamerası", true, null)),
                Build("Eve Geliş", "Salonu aydınlatır, klimayı 22 °C'ye ayarlar, perdeyi açar.",
                    ("Tavan Lambası", true, 80), ("Klima", true, 22), ("Perde", true, 100)),
                Build("Gece Modu", "Salonu kapatır, gece lambasını kısık açar, perdeyi kapatır, kapıyı kilitler.",
                    ("Tavan Lambası", false, null), ("Televizyon", false, null), ("Perde", true, 0),
                    ("Gece Lambası", true, 20), ("Termostat", true, 21), ("Kapı Kilidi", true, null)),
                Build("Film Modu", "Salon ışığını kısar, perdeyi kapatır ve televizyonu açar.",
                    ("Tavan Lambası", true, 15), ("Perde", true, 0), ("Televizyon", true, null)));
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
