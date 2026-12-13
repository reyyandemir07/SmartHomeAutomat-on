using WinFormsApp1.Services;

namespace WinFormsApp1.Forms
{
    public partial class LoginForm : Form
    {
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

            if (_auth.Login(txtUsername.Text, txtPassword.Text) is not null)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            _failedAttempts++;
            lblError.Text = "Kullanıcı adı veya şifre hatalı.";
            txtPassword.Clear();
            txtPassword.Focus();

            if (_failedAttempts >= 5)
            {
                MessageBox.Show("Çok fazla hatalı deneme yapıldı. Uygulama kapatılıyor.",
                    "Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
