using DevExpress.XtraGrid.Views.Grid;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Users
{
    /// <summary>Kullanıcıları listeleme, ekleme, düzenleme ve silme ekranı (yalnızca yönetici).</summary>
    public class UserManagementForm : ManagementFormBase
    {
        private readonly UserService _users;

        public UserManagementForm(UserService users)
        {
            _users = users;
            Text = "Kullanıcı Yönetimi";
            Width = 600;
        }

        protected override System.Collections.IList LoadRows() =>
            _users.GetAll().Select(UserRow.FromUser).ToList();

        protected override void ConfigureColumns(GridView v)
        {
            v.Columns[nameof(UserRow.Id)].Visible = false;
            v.Columns[nameof(UserRow.Role)].Visible = false;
            v.Columns[nameof(UserRow.Username)].Caption = "Kullanıcı adı";
            v.Columns[nameof(UserRow.RoleName)].Caption = "Rol";
            v.Columns[nameof(UserRow.IsCurrentUser)].Caption = "Oturumdaki kullanıcı";
        }

        protected override bool AddItem()
        {
            using var dialog = new UserEditDialog(_users, null);
            return dialog.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool EditItem(object row)
        {
            using var dialog = new UserEditDialog(_users, (UserRow)row);
            return dialog.ShowDialog(this) == DialogResult.OK;
        }

        protected override void DeleteItem(object row) => _users.Delete(((UserRow)row).Id);

        protected override string DeleteConfirmText(object row) =>
            $"\"{((UserRow)row).Username}\" kullanıcısı silinsin mi?";
    }
}
