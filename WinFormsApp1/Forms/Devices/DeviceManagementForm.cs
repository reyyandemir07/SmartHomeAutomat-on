using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Devices
{
    /// <summary>Cihazları listeleme, ekleme, düzenleme ve silme ekranı (yalnızca yönetici).</summary>
    public class DeviceManagementForm : ManagementFormBase
    {
        private static readonly string[] VisibleColumns =
        {
            nameof(DeviceRow.DeviceName), nameof(DeviceRow.TypeName), nameof(DeviceRow.RoomName),
            nameof(DeviceRow.StatusText), nameof(DeviceRow.PowerWatts)
        };

        private readonly DeviceService _devices;
        private readonly RoomService _rooms;

        public DeviceManagementForm(DeviceService devices, RoomService rooms)
        {
            _devices = devices;
            _rooms = rooms;
            Text = "Cihaz Yönetimi";
            Width = 860;
        }

        protected override System.Collections.IList LoadRows() =>
            _devices.GetAll().Select(DeviceRow.FromDevice).ToList();

        protected override void ConfigureColumns(GridView v)
        {
            foreach (GridColumn column in v.Columns)
                column.Visible = VisibleColumns.Contains(column.FieldName);

            for (int i = 0; i < VisibleColumns.Length; i++)
                v.Columns[VisibleColumns[i]].VisibleIndex = i;

            v.Columns[nameof(DeviceRow.DeviceName)].Caption = "Cihaz";
            v.Columns[nameof(DeviceRow.TypeName)].Caption = "Tür";
            v.Columns[nameof(DeviceRow.RoomName)].Caption = "Oda";
            v.Columns[nameof(DeviceRow.StatusText)].Caption = "Durum";
            v.Columns[nameof(DeviceRow.PowerWatts)].Caption = "Tüketim";
            v.Columns[nameof(DeviceRow.PowerWatts)].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            v.Columns[nameof(DeviceRow.PowerWatts)].DisplayFormat.FormatString = "0.# W";

            // Odaya göre gruplanmış göster.
            v.Columns[nameof(DeviceRow.RoomName)].GroupIndex = 0;
            v.ExpandAllGroups();
        }

        protected override bool AddItem()
        {
            List<Room> rooms = _rooms.GetAll();
            if (rooms.Count == 0)
                throw new ValidationException("Cihaz eklemeden önce en az bir oda oluşturmalısınız.");

            int? defaultRoom = (view.GetFocusedRow() as DeviceRow)?.RoomId;
            using var dialog = new DeviceEditDialog(_devices, null, rooms, defaultRoom);
            return dialog.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool EditItem(object row)
        {
            using var dialog = new DeviceEditDialog(_devices, (DeviceRow)row, _rooms.GetAll());
            return dialog.ShowDialog(this) == DialogResult.OK;
        }

        protected override void DeleteItem(object row) => _devices.Delete(((DeviceRow)row).Id);

        protected override string DeleteConfirmText(object row) =>
            $"\"{((DeviceRow)row).DeviceName}\" cihazı silinsin mi?";
    }
}
