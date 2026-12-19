using DevExpress.XtraEditors;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Users
{
    /// <summary>Oturumdaki kullanıcının kendi şifresini değiştirdiği pencere (her rol kullanabilir).</summary>
    public class ChangePasswordDialog : EditDialogBase
    {
        private readonly UserService _users;
        private readonly TextEdit _txtCurrent;
        private readonly TextEdit _txtNew;
        private readonly TextEdit _txtRepeat;

        public ChangePasswordDialog(UserService users)
        {
            _users = users;
            Text = "Şifre Değiştir";

            _txtCurrent = AddField("Mevcut şifre", PasswordBox());
            _txtNew = AddField("Yeni şifre", PasswordBox());
            _txtNew.Properties.NullValuePrompt = $"En az {UserService.MinPasswordLength} karakter";
            _txtRepeat = AddField("Yeni şifre (tekrar)", PasswordBox());
        }

        private static TextEdit PasswordBox()
        {
            var edit = new TextEdit();
            edit.Properties.UseSystemPasswordChar = true;
            return edit;
        }

        protected override void Save()
        {
            if (_txtNew.Text != _txtRepeat.Text)
                throw new ValidationException("Yeni şifreler birbiriyle aynı değil.");
            if (_txtNew.Text == _txtCurrent.Text)
                throw new ValidationException("Yeni şifre mevcut şifreyle aynı olamaz.");

            _users.ChangeOwnPassword(_txtCurrent.Text, _txtNew.Text);
            XtraMessageBox.Show(this, "Şifreniz değiştirildi.", "Şifre Değiştir", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
