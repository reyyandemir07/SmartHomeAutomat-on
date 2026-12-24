using WinFormsApp1.Ai;
using WinFormsApp1.Data;
using WinFormsApp1.Forms;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Hiçbir yerde yakalanmamış bir hata olursa uygulama sessizce çökmesin; kullanıcıya anlaşılır mesaj gösterilsin.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => ShowUnexpectedError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                    ShowUnexpectedError(ex);
            };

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
                using var main = new MainForm(rooms, devices, users, scenes, activity, AssistantFactory.Create(devices, activity));
                Application.Run(main);

                if (!main.LoggedOut)
                    return;

                auth.Logout();
            }
        }

        private static void ShowUnexpectedError(Exception ex)
        {
            string message = ex switch
            {
                ValidationException => ex.Message,
                UnauthorizedAccessException => ex.Message,
                _ => $"Beklenmeyen bir hata oluştu. İşlem tamamlanamadı.\n\nAyrıntı: {ex.Message}"
            };
            DevExpress.XtraEditors.XtraMessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
