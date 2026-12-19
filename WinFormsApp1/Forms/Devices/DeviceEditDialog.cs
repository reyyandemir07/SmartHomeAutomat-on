using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Devices
{
    /// <summary>Cihaz ekleme ve düzenleme penceresi.</summary>
    public class DeviceEditDialog : EditDialogBase
    {
        private readonly DeviceService _devices;
        private readonly DeviceRow? _existing;
        private readonly TextEdit _txtName;
        private readonly ImageComboBoxEdit _cmbType;
        private readonly LookUpEdit _lkpRoom;
        private readonly SpinEdit _spnValue;
        private bool _valueApplies;

        /// <param name="existing">Düzenlenecek cihaz; yeni cihaz için null.</param>
        /// <param name="rooms">Seçilebilecek odalar.</param>
        /// <param name="defaultRoomId">Yeni cihazda önceden seçili oda.</param>
        public DeviceEditDialog(DeviceService devices, DeviceRow? existing, IList<Room> rooms, int? defaultRoomId = null)
        {
            _devices = devices;
            _existing = existing;
            Text = existing is null ? "Yeni Cihaz" : "Cihazı Düzenle";

            _txtName = AddField("Cihaz adı", new TextEdit());
            _txtName.Properties.MaxLength = 100;
            _txtName.Properties.NullValuePrompt = "örn. Masa Lambası";

            _cmbType = AddField("Tür", new ImageComboBoxEdit());
            foreach (DeviceType type in DeviceFactory.SupportedTypes)
                _cmbType.Properties.Items.Add(new ImageComboBoxItem(type.DisplayName(), type));
            _cmbType.SelectedIndexChanged += (_, _) => UpdateValueField();

            _lkpRoom = AddField("Oda", new LookUpEdit());
            _lkpRoom.Properties.DataSource = rooms.Select(r => new { r.Id, r.RoomName, r.Floor }).ToList();
            _lkpRoom.Properties.DisplayMember = nameof(Room.RoomName);
            _lkpRoom.Properties.ValueMember = nameof(Room.Id);
            _lkpRoom.Properties.NullText = "Oda seçin";
            _lkpRoom.Properties.ShowHeader = false;
            _lkpRoom.Properties.Columns.Add(new LookUpColumnInfo(nameof(Room.RoomName), "Oda"));
            _lkpRoom.Properties.Columns.Add(new LookUpColumnInfo(nameof(Room.Floor), "Kat"));

            _spnValue = AddField("Başlangıç değeri", new SpinEdit());
            _spnValue.Properties.IsFloatValue = false;

            if (existing is null)
            {
                _cmbType.EditValue = DeviceType.Light;
                _lkpRoom.EditValue = defaultRoomId ?? rooms.FirstOrDefault()?.Id;
            }
            else
            {
                // Tür değişirse nesnenin sınıfı da değişir; bu yüzden türü değiştirmek yerine silip yeniden eklenir.
                _txtName.Text = existing.DeviceName;
                _cmbType.EditValue = existing.Type;
                _cmbType.Enabled = false;
                _lkpRoom.EditValue = existing.RoomId;
                SetFieldVisible(_spnValue, false); // değer ana ekrandan kaydırıcıyla ayarlanır
            }

            UpdateValueField();
        }

        /// <summary>Seçilen türün değer aralığını, o türden geçici bir nesne üreterek öğrenir.</summary>
        private void UpdateValueField()
        {
            if (_existing is not null || _cmbType.EditValue is not DeviceType type)
                return;

            Device sample = DeviceFactory.Create(type, "örnek", 0);
            _valueApplies = sample is AdjustableDevice;
            if (sample is AdjustableDevice adjustable)
            {
                _spnValue.Properties.MinValue = adjustable.MinValue;
                _spnValue.Properties.MaxValue = adjustable.MaxValue;
                _spnValue.Value = adjustable.DefaultValue;
                SetFieldVisible(_spnValue, true);
                _spnValue.Properties.NullValuePrompt = $"{adjustable.MinValue}-{adjustable.MaxValue} {adjustable.Unit}";
            }
            else
            {
                SetFieldVisible(_spnValue, false);
            }
        }

        protected override void Save()
        {
            if (_lkpRoom.EditValue is not int roomId)
                throw new ValidationException("Lütfen bir oda seçin.");

            if (_existing is not null)
            {
                _devices.Update(_existing.Id, _txtName.Text, roomId);
                return;
            }

            if (_cmbType.EditValue is not DeviceType type)
                throw new ValidationException("Lütfen cihaz türünü seçin.");

            int? value = _valueApplies ? (int)_spnValue.Value : null;
            _devices.Add(type, _txtName.Text, roomId, value);
        }
    }
}
