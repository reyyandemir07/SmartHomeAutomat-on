using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Security;

namespace WinFormsApp1.Services
{
    public class UserService : ServiceBase
    {
        public const int MinPasswordLength = 6;

        public UserService(Func<SmartHomeDbContext> dbFactory) : base(dbFactory) { }

        public List<User> GetAll()
        {
            RequireAdmin();
            return Execute(db => db.Users.AsNoTracking().OrderBy(u => u.Username).ToList());
        }

        public User Add(string username, string password, UserRole role)
        {
            RequireAdmin();
            ValidatePassword(password);
            var user = new User { Username = username, PasswordHash = PasswordHasher.Hash(password), Role = role };

            return Execute(db =>
            {
                var repo = new Repository<User>(db);
                string lower = user.Username.ToLower();
                if (repo.Any(u => u.Username.ToLower() == lower))
                    throw new ValidationException($"\"{user.Username}\" kullanıcı adı zaten alınmış.");
                repo.Add(user);
                Log(db, ActivityCategory.Management, $"Kullanıcı eklendi: {user.Username} ({RoleName(user.Role)})");
                repo.SaveChanges();
                return user;
            });
        }

        public void ChangeRole(int userId, UserRole role)
        {
            RequireAdmin();
            Execute(db =>
            {
                var repo = new Repository<User>(db);
                User user = repo.GetById(userId) ?? throw new ValidationException("Kullanıcı bulunamadı.");
                if (user.Role == UserRole.Admin && role != UserRole.Admin)
                    EnsureAnotherAdmin(repo, userId);
                user.Role = role;
                Log(db, ActivityCategory.Management, $"Rol değiştirildi: {user.Username} → {RoleName(role)}");
                repo.SaveChanges();
            });
        }

        public void ResetPassword(int userId, string newPassword)
        {
            RequireAdmin();
            ValidatePassword(newPassword);
            Execute(db =>
            {
                var repo = new Repository<User>(db);
                User user = repo.GetById(userId) ?? throw new ValidationException("Kullanıcı bulunamadı.");
                user.PasswordHash = PasswordHasher.Hash(newPassword);
                Log(db, ActivityCategory.Management, $"Şifre sıfırlandı: {user.Username}");
                repo.SaveChanges();
            });
        }

        /// <summary>Oturumdaki kullanıcının kendi şifresini değiştirmesi.</summary>
        public void ChangeOwnPassword(string currentPassword, string newPassword)
        {
            User current = Session.CurrentUser ?? throw new UnauthorizedAccessException("Oturum açılmamış.");
            ValidatePassword(newPassword);
            Execute(db =>
            {
                var repo = new Repository<User>(db);
                User user = repo.GetById(current.Id) ?? throw new ValidationException("Kullanıcı bulunamadı.");
                if (!PasswordHasher.Verify(currentPassword, user.PasswordHash))
                    throw new ValidationException("Mevcut şifre hatalı.");
                user.PasswordHash = PasswordHasher.Hash(newPassword);
                Log(db, ActivityCategory.Login, "Kendi şifresini değiştirdi");
                repo.SaveChanges();
            });
        }

        public void Delete(int userId)
        {
            RequireAdmin();
            if (Session.CurrentUser?.Id == userId)
                throw new ValidationException("Oturum açtığınız kullanıcıyı silemezsiniz.");

            Execute(db =>
            {
                var repo = new Repository<User>(db);
                User user = repo.GetById(userId) ?? throw new ValidationException("Kullanıcı bulunamadı.");
                if (user.Role == UserRole.Admin)
                    EnsureAnotherAdmin(repo, userId);
                repo.Delete(user);
                Log(db, ActivityCategory.Management, $"Kullanıcı silindi: {user.Username}");
                repo.SaveChanges();
            });
        }

        private static string RoleName(UserRole role) => role == UserRole.Admin ? "Yönetici" : "Kullanıcı";

        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
                throw new ValidationException($"Şifre en az {MinPasswordLength} karakter olmalıdır.");
        }

        private static void EnsureAnotherAdmin(IRepository<User> repo, int userId)
        {
            if (!repo.Any(u => u.Id != userId && u.Role == UserRole.Admin))
                throw new ValidationException("Sistemde en az bir yönetici kalmalıdır.");
        }
    }
}
