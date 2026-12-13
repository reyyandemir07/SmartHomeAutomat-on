using DevExpress.XtraGrid.Views.Grid;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Rooms
{
    /// <summary>Odaları listeleme, ekleme, düzenleme ve silme ekranı (yalnızca yönetici).</summary>
    public class RoomManagementForm : ManagementFormBase
    {
        private readonly RoomService _rooms;
        private List<RoomRow> _rows = new();

        public RoomManagementForm(RoomService rooms)
        {
            _rooms = rooms;
            Text = "Oda Yönetimi";
        }

        protected override System.Collections.IList LoadRows()
        {
            _rows = _rooms.GetAll().Select(RoomRow.FromRoom).ToList();
            return _rows;
        }

        protected override void ConfigureColumns(GridView v)
        {
            v.Columns[nameof(RoomRow.Id)].Visible = false;
            v.Columns[nameof(RoomRow.IsAllRooms)].Visible = false;
            v.Columns[nameof(RoomRow.RoomName)].Caption = "Oda";
            v.Columns[nameof(RoomRow.Floor)].Caption = "Kat";
            v.Columns[nameof(RoomRow.DeviceCount)].Caption = "Cihaz sayısı";
            v.Columns[nameof(RoomRow.ActiveCount)].Caption = "Açık cihaz";
        }

        protected override bool AddItem()
        {
            using var dialog = new RoomEditDialog(_rooms, null, KnownFloors());
            return dialog.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool EditItem(object row)
        {
            using var dialog = new RoomEditDialog(_rooms, (RoomRow)row, KnownFloors());
            return dialog.ShowDialog(this) == DialogResult.OK;
        }

        protected override void DeleteItem(object row) => _rooms.Delete(((RoomRow)row).Id);

        protected override string DeleteConfirmText(object row)
        {
            var room = (RoomRow)row;
            return room.DeviceCount == 0
                ? $"\"{room.RoomName}\" odası silinsin mi?"
                : $"\"{room.RoomName}\" odası ve içindeki {room.DeviceCount} cihaz silinecek. Devam edilsin mi?";
        }

        private IEnumerable<string> KnownFloors() =>
            new[] { "Bodrum Kat", "Zemin Kat", "1. Kat", "2. Kat", "Çatı Katı" }
                .Concat(_rows.Select(r => r.Floor).Where(f => !string.IsNullOrWhiteSpace(f)));
    }
}
