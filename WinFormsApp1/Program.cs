using WinFormsApp1.Ai;
using WinFormsApp1.Data;
using WinFormsApp1.Forms;
using WinFormsApp1.Services;

namespace WinFormsApp1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // DevExpress görünümü: modern tema ve tüm formlarda tutarlı yazı tipi.
            DevExpress.Skins.SkinManager.EnableFormSkins();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.SkinStyle.WXI);
            DevExpress.XtraEditors.WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);

            Func<SmartHomeDbContext> dbFactory = () => new SmartHomeDbContext();

            try
            {
                using var db = dbFactory();
                DbSeeder.Initialize(db);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı hazırlanamadı:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var auth = new AuthService(dbFactory);
            var rooms = new RoomService(dbFactory);
            var devices = new DeviceService(dbFactory);
            var users = new UserService(dbFactory);
            var scenes = new SceneService(dbFactory);
            var activity = new ActivityLogService(dbFactory);

            // Kullanıcı "Çıkış Yap" dedikçe giriş ekranına dön.
            while (true)
            {
                using (var login = new LoginForm(auth))
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                // Her oturuma yeni asistan: önceki kullanıcının sohbet geçmişi taşınmaz.
                using var main = new MainForm(rooms, devices, users, scenes, activity, new ClaudeAssistant(devices, activity));
                Application.Run(main);

                if (!main.LoggedOut)
                    return;

                auth.Logout();
            }
        }
    }
}
