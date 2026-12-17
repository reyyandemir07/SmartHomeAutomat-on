using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Scenes
{
    /// <summary>Senaryo düzenleme tablosunda bir adım.</summary>
    public class SceneStepRow
    {
        public int? DeviceId { get; set; }
        public bool TurnOn { get; set; } = true;
        public int? Value { get; set; }
    }

    /// <summary>Senaryo ekleme/düzenleme penceresi: ad, açıklama ve cihaz adımları tablosu.</summary>
    public class SceneEditDialog : EditDialogBase
    {
        private readonly SceneService _scenes;
        private readonly Scene? _existing;
        private readonly Dictionary<int, Device> _devices;
        private readonly TextEdit _txtName;
        private readonly MemoEdit _txtDescription;
        private readonly GridView _view;
        private readonly BindingList<SceneStepRow> _steps;

        public SceneEditDialog(SceneService scenes, IList<Device> devices, Scene? existing)
        {
            _scenes = scenes;
            _existing = existing;
            _devices = devices.ToDictionary(d => d.Id);
            Text = existing is null ? "Yeni Senaryo" : "Senaryoyu Düzenle";
            Width = 640;

            _txtName = AddField("Senaryo adı", new TextEdit());
            _txtName.Properties.MaxLength = 100;
            _txtName.Properties.NullValuePrompt = "örn. Sabah Modu";

            _txtDescription = AddField("Açıklama", new MemoEdit());
            _txtDescription.Properties.MaxLength = 250;

            _steps = new BindingList<SceneStepRow>(existing?.Actions
                .Select(a => new SceneStepRow { DeviceId = a.DeviceId, TurnOn = a.TurnOn, Value = a.Value })
                .ToList() ?? new List<SceneStepRow>());

            var grid = new GridControl();
            _view = new GridView(grid);
            grid.MainView = _view;
            grid.DataSource = _steps;
            ConfigureGrid(grid, devices);
            AddControl("Adımlar (yeni satıra cihaz seçerek ekleyin, silmek için satırda Delete'e basın)", grid, 240);

            if (existing is not null)
            {
                _txtName.Text = existing.Name;
                _txtDescription.Text = existing.Description;
            }
        }

        private void ConfigureGrid(GridControl grid, IList<Device> devices)
        {
            var lookup = new RepositoryItemLookUpEdit
            {
                DataSource = devices.Select(d => new { d.Id, d.DeviceName, Room = d.Room?.RoomName ?? "" }).ToList(),
                DisplayMember = "DeviceName",
                ValueMember = "Id",
                NullText = "Cihaz seçin",
                ShowHeader = false
            };
            lookup.Columns.Add(new LookUpColumnInfo("DeviceName", "Cihaz"));
            lookup.Columns.Add(new LookUpColumnInfo("Room", "Oda"));

            var check = new RepositoryItemCheckEdit();
            var spin = new RepositoryItemSpinEdit { IsFloatValue = false, AllowNullInput = DevExpress.Utils.DefaultBoolean.True };
            var empty = new RepositoryItemTextEdit { ReadOnly = true, NullText = "—" };
            grid.RepositoryItems.AddRange(new RepositoryItem[] { lookup, check, spin, empty });

            // Sütunlar açıkça tanımlanır: form gösterilmeden PopulateColumns sütun üretmez.
            var colDevice = _view.Columns.AddVisible(nameof(SceneStepRow.DeviceId), "Cihaz");
            colDevice.ColumnEdit = lookup;
            colDevice.Width = 260;
            var colOn = _view.Columns.AddVisible(nameof(SceneStepRow.TurnOn), "Aç");
            colOn.ColumnEdit = check;
            colOn.Width = 60;
            var colValue = _view.Columns.AddVisible(nameof(SceneStepRow.Value), "Değer");

            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsView.NewItemRowPosition = NewItemRowPosition.Bottom;
            _view.OptionsView.ShowIndicator = false;
            _view.OptionsCustomization.AllowSort = false;
            _view.OptionsCustomization.AllowFilter = false;
            _view.NewItemRowText = "Yeni adım eklemek için tıklayın";

            var spins = new Dictionary<(int, int), RepositoryItemSpinEdit>();
            // Değer yalnızca açılacak ve ayarlanabilir cihazlarda girilir; aralık o cihaza göre ayarlanır.
            _view.CustomRowCellEdit += (_, e) =>
            {
                if (e.Column != colValue || _view.GetRow(e.RowHandle) is not SceneStepRow row)
                    return;
                if (row.TurnOn && row.DeviceId is int id && _devices.TryGetValue(id, out Device? d) && d is IAdjustable a)
                {
                    if (!spins.TryGetValue((a.MinValue, a.MaxValue), out RepositoryItemSpinEdit? item))
                    {
                        item = (RepositoryItemSpinEdit)spin.Clone();
                        item.MinValue = a.MinValue;
                        item.MaxValue = a.MaxValue;
                        grid.RepositoryItems.Add(item);
                        spins[(a.MinValue, a.MaxValue)] = item;
                    }
                    e.RepositoryItem = item;
                }
                else
                {
                    e.RepositoryItem = empty;
                }
            };
            _view.CustomColumnDisplayText += (_, e) =>
            {
                if (e.Column == colValue && e.ListSourceRowIndex >= 0 && e.ListSourceRowIndex < _steps.Count)
                {
                    SceneStepRow row = _steps[e.ListSourceRowIndex];
                    if (row.Value is int v && row.DeviceId is int id && _devices.TryGetValue(id, out Device? d) && d is IAdjustable a && row.TurnOn)
                        e.DisplayText = $"{v} {a.Unit}";
                    else
                        e.DisplayText = "—";
                }
            };
            _view.CellValueChanged += (_, e) =>
            {
                // Cihaz seçilince varsayılan değeri cihazın şu anki değeri yap.
                if (e.Column == colDevice && _view.GetRow(e.RowHandle) is SceneStepRow row
                    && row.DeviceId is int id && _devices.TryGetValue(id, out Device? d))
                {
                    row.Value = (d as IAdjustable)?.Value;
                    _view.RefreshRow(e.RowHandle);
                }
            };
            _view.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Delete && _view.FocusedRowHandle >= 0 && !_view.IsEditing)
                {
                    _view.DeleteRow(_view.FocusedRowHandle);
                    e.Handled = true;
                }
            };
        }

        protected override void Save()
        {
            _view.CloseEditor();
            _view.UpdateCurrentRow();

            if (_steps.Any(s => s.DeviceId is null))
                throw new ValidationException("Her adımda bir cihaz seçilmelidir.");

            var steps = _steps.Select(s => new SceneStep(s.DeviceId!.Value, s.TurnOn, s.Value)).ToList();
            if (_existing is null)
                _scenes.Add(_txtName.Text, _txtDescription.Text, steps);
            else
                _scenes.Update(_existing.Id, _txtName.Text, _txtDescription.Text, steps);
        }
    }
}
