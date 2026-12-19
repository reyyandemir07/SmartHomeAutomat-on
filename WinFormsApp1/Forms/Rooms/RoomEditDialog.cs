using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Rooms
{
    /// <summary>Oda ekleme ve düzenleme penceresi.</summary>
    public class RoomEditDialog : EditDialogBase
    {
        private readonly RoomService _rooms;
        private readonly RoomRow? _existing;
        private readonly TextEdit _txtName;
        private readonly ComboBoxEdit _cmbFloor;

        /// <param name="existing">Düzenlenecek oda; yeni oda için null.</param>
        /// <param name="knownFloors">Kat listesinde önerilecek değerler.</param>
        public RoomEditDialog(RoomService rooms, RoomRow? existing, IEnumerable<string> knownFloors)
        {
            _rooms = rooms;
            _existing = existing;
            Text = existing is null ? "Yeni Oda" : "Odayı Düzenle";

            _txtName = AddField("Oda adı", new TextEdit());
            _txtName.Properties.MaxLength = 100;
            _txtName.Properties.NullValuePrompt = "örn. Çalışma Odası";

            _cmbFloor = AddField("Kat", new ComboBoxEdit());
            _cmbFloor.Properties.TextEditStyle = TextEditStyles.Standard; // listede yoksa yazılabilir
            _cmbFloor.Properties.MaxLength = 50;
            _cmbFloor.Properties.Items.AddRange(knownFloors.Distinct().OrderBy(f => f).ToArray());

            if (existing is not null)
            {
                _txtName.Text = existing.RoomName;
                _cmbFloor.Text = existing.Floor;
            }
        }

        protected override void Save()
        {
            if (_existing is null)
                _rooms.Add(_txtName.Text, _cmbFloor.Text);
            else
                _rooms.Update(_existing.Id, _txtName.Text, _cmbFloor.Text);
        }
    }
}
