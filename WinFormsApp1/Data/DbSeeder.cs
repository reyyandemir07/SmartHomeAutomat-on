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
                    new Room
                    {
                        RoomName = "Salon",
                        Floor = "Zemin Kat",
                        Devices =
                        {
                            new Device { DeviceName = "Tavan Lambası", DeviceType = DeviceType.Light, Value = 80 },
                            new Device { DeviceName = "Klima", DeviceType = DeviceType.Thermostat, Value = 22 },
                            new Device { DeviceName = "Televizyon", DeviceType = DeviceType.Tv },
                            new Device { DeviceName = "Perde", DeviceType = DeviceType.Curtain, Value = 100 }
                        }
                    },
                    new Room
                    {
                        RoomName = "Mutfak",
                        Floor = "Zemin Kat",
                        Devices =
                        {
                            new Device { DeviceName = "Mutfak Lambası", DeviceType = DeviceType.Light, Value = 100 },
                            new Device { DeviceName = "Kahve Makinesi Prizi", DeviceType = DeviceType.Plug }
                        }
                    },
                    new Room
                    {
                        RoomName = "Yatak Odası",
                        Floor = "1. Kat",
                        Devices =
                        {
                            new Device { DeviceName = "Gece Lambası", DeviceType = DeviceType.Light, Value = 30 },
                            new Device { DeviceName = "Termostat", DeviceType = DeviceType.Thermostat, Value = 20 }
                        }
                    },
                    new Room
                    {
                        RoomName = "Giriş",
                        Floor = "Zemin Kat",
                        Devices =
                        {
                            new Device { DeviceName = "Kapı Kilidi", DeviceType = DeviceType.DoorLock, IsActive = true },
                            new Device { DeviceName = "Güvenlik Kamerası", DeviceType = DeviceType.Camera, IsActive = true }
                        }
                    });
            }

            db.SaveChanges();
        }
    }
}
