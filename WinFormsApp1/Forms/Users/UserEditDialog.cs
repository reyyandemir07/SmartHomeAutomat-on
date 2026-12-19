using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Users
{
    /// <summary>Kullanıcı ekleme ve düzenleme (rol değiştirme, şifre sıfırlama) penceresi.</summary>
    public class UserEditDialog : EditDialogBase
    {
        private readonly UserService _users;
        private readonly UserRow? _existing;
        private readonly TextEdit _txtUsername;
        private readonly TextEdit _txtPassword;
        private readonly TextEdit _txtPasswordRepeat;
        private readonly ImageComboBoxEdit _cmbRole;

        public UserEditDialog(UserService users, UserRow? existing)
        {
            _users = users;
            _existing = existing;
            Text = existing is null ? "Yeni Kullanıcı" : "Kullanıcıyı Düzenle";

            _txtUsername = AddField("Kullanıcı adı", new TextEdit());
            _txtUsername.Properties.MaxLength = 50;

            string passwordCaption = existing is null ? "Şifre" : "Yeni şifre (değiştirmeyecekseniz boş bırakın)";
            _txtPassword = AddField(passwordCaption, new TextEdit());
            _txtPassword.Properties.UseSystemPasswordChar = true;
            _txtPassword.Properties.NullValuePrompt = $"En az {UserService.MinPasswordLength} karakter";

            _txtPasswordRepeat = AddField("Şifre (tekrar)", new TextEdit());
            _txtPasswordRepeat.Properties.UseSystemPasswordChar = true;

            _cmbRole = AddField("Rol", new ImageComboBoxEdit());
            foreach (UserRole role in Enum.GetValues<UserRole>())
                _cmbRole.Properties.Items.Add(new ImageComboBoxItem(UserRow.RoleDisplayName(role), role));
            _cmbRole.EditValue = UserRole.User;

            if (existing is not null)
            {
                _txtUsername.Text = existing.Username;
                _txtUsername.Properties.ReadOnly = true;
                _cmbRole.EditValue = existing.Role;
            }
        }

        protected override void Save()
        {
            string password = _txtPassword.Text;
            if (password != _txtPasswordRepeat.Text)
                throw new ValidationException("Girilen şifreler birbiriyle aynı değil.");

            var role = (UserRole)_cmbRole.EditValue;

            if (_existing is null)
            {
                _users.Add(_txtUsername.Text, password, role);
                return;
            }

            if (role != _existing.Role)
            {
                _users.ChangeRole(_existing.Id, role);
                if (_existing.IsCurrentUser && Session.CurrentUser is not null)
                    Session.CurrentUser.Role = role;
            }

            if (!string.IsNullOrEmpty(password))
                _users.ResetPassword(_existing.Id, password);
        }
    }
}
