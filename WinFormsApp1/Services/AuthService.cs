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
            {
                WriteLog("Başarısız giriş denemesi", name);
                return null;
            }

            Session.CurrentUser = user;
            WriteLog("Oturum açtı", user.Username);
            return user;
        }

        public void Logout()
        {
            if (Session.CurrentUser is { } user)
                WriteLog("Oturumu kapattı", user.Username);
            Session.CurrentUser = null;
        }

        private void WriteLog(string message, string username)
        {
            // Kullanıcı adı alanı sınırlı; uzun ya da hatalı denemeler kısaltılır.
            string name = username.Length > 50 ? username[..50] : username;
            try
            {
                Execute(db =>
                {
                    Log(db, ActivityCategory.Login, message, name);
                    db.SaveChanges();
                });
            }
            catch
            {
                // Günlüğün yazılamaması (ör. veritabanı kilitli) girişi engellememeli.
            }
        }
    }
}
