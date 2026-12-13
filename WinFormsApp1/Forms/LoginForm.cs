using DevExpress.XtraEditors;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms
{
    public partial class LoginForm : XtraForm
    {
        private const int MaxFailedAttempts = 5;

        private readonly AuthService _auth;
        private int _failedAttempts;

        public LoginForm(AuthService auth)
        {
            _auth = auth;
            InitializeComponent();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                lblError.Text = "Kullanıcı adı ve şifre boş bırakılamaz.";
                return;
            }

            try
            {
                if (_auth.Login(txtUsername.Text, txtPassword.Text) is not null)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Giriş sırasında bir hata oluştu:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _failedAttempts++;
            lblError.Text = $"Kullanıcı adı veya şifre hatalı. (Kalan deneme: {MaxFailedAttempts - _failedAttempts})";
            txtPassword.EditValue = null;
            txtPassword.Focus();

            if (_failedAttempts >= MaxFailedAttempts)
            {
                XtraMessageBox.Show("Çok fazla hatalı deneme yapıldı. Uygulama kapatılıyor.",
                    "Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.Properties.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
