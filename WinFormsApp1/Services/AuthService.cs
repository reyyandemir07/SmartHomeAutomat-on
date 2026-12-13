using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Security;

namespace WinFormsApp1.Services
{
    /// <summary>Uygulamada oturum açmış kullanıcıyı tutar.</summary>
    public static class Session
    {
        public static User? CurrentUser { get; set; }
        public static bool IsAdmin => CurrentUser?.IsAdmin == true;
    }

    public class AuthService
    {
        private readonly Func<SmartHomeDbContext> _dbFactory;

        public AuthService(Func<SmartHomeDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        /// <summary>Bilgiler doğruysa kullanıcıyı döndürür ve oturuma kaydeder; değilse null.</summary>
        public User? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            using var db = _dbFactory();
            string name = username.Trim();
            User? user = db.Users.FirstOrDefault(u => u.Username == name);

            if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
                return null;

            Session.CurrentUser = user;
            return user;
        }

        public void Logout() => Session.CurrentUser = null;
    }
}
