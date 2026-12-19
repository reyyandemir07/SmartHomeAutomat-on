using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1.Services
{
    public class RoomService : ServiceBase
    {
        public RoomService(Func<SmartHomeDbContext> dbFactory) : base(dbFactory) { }

        /// <summary>Odaları cihazlarıyla birlikte, ada göre sıralı döndürür.</summary>
        public List<Room> GetAll() => Execute(db =>
            db.Rooms.AsNoTracking()
                .Include(r => r.Devices)
                .OrderBy(r => r.RoomName)
                .ToList());

        public Room Add(string roomName, string floor)
        {
            RequireAdmin();
            var room = new Room { RoomName = roomName, Floor = floor };

            return Execute(db =>
            {
                var repo = new Repository<Room>(db);
                EnsureUniqueName(repo, room.RoomName, excludeId: 0);
                repo.Add(room);
                Log(db, ActivityCategory.Management, $"Oda eklendi: {room.RoomName}");
                repo.SaveChanges();
                return room;
            });
        }

        public void Update(int roomId, string roomName, string floor)
        {
            RequireAdmin();
            Execute(db =>
            {
                var repo = new Repository<Room>(db);
                Room room = repo.GetById(roomId) ?? throw new ValidationException("Oda bulunamadı.");
                room.RoomName = roomName;
                room.Floor = floor;
                EnsureUniqueName(repo, room.RoomName, excludeId: roomId);
                Log(db, ActivityCategory.Management, $"Oda güncellendi: {room.RoomName}");
                repo.SaveChanges();
            });
        }

        /// <summary>Odayı ve içindeki tüm cihazları siler.</summary>
        public void Delete(int roomId)
        {
            RequireAdmin();
            Execute(db =>
            {
                var repo = new Repository<Room>(db);
                Room room = repo.GetById(roomId) ?? throw new ValidationException("Oda bulunamadı.");
                repo.Delete(room);
                Log(db, ActivityCategory.Management, $"Oda silindi: {room.RoomName}");
                repo.SaveChanges();
            });
        }

        private static void EnsureUniqueName(IRepository<Room> repo, string name, int excludeId)
        {
            string lower = name.ToLower();
            if (repo.Any(r => r.Id != excludeId && r.RoomName.ToLower() == lower))
                throw new ValidationException($"\"{name}\" adında bir oda zaten var.");
        }
    }
}
