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

    public class AuthService : ServiceBase
    {
        public AuthService(Func<SmartHomeDbContext> dbFactory) : base(dbFactory) { }

        /// <summary>Bilgiler doğruysa kullanıcıyı döndürür ve oturuma kaydeder; değilse null.</summary>
        public User? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            string name = username.Trim();
            User? user = Execute(db => new Repository<User>(db).Find(u => u.Username == name).FirstOrDefault());

            if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
                return null;

            Session.CurrentUser = user;
            return user;
        }

        public void Logout() => Session.CurrentUser = null;
    }
}
