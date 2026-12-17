using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using WinFormsApp1.Ai;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Forms.Devices;
using WinFormsApp1.Forms.Rooms;
using WinFormsApp1.Forms.Scenes;
using WinFormsApp1.Forms.Users;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms
{
    /// <summary>
    /// Ana kontrol ekranı: solda odalar, sağda seçili odanın cihazları.
    /// Cihazlar tablodan açılıp kapatılır ve değerleri kaydırıcıyla ayarlanır.
    /// </summary>
    public partial class MainForm : RibbonForm
    {
        private readonly RoomService _rooms;
        private readonly DeviceService _devices;
        private readonly UserService _users;
        private readonly SceneService _scenes;
        private readonly ActivityLogService _activity;
        private readonly IAiAssistant _assistant;
        private AssistantForm? _assistantForm;

        // Her değer aralığı (min, max) için bir kaydırıcı editörü; satıra göre doğru olanı seçilir.
        private readonly Dictionary<(int Min, int Max), RepositoryItemTrackBar> _trackBars = new();

        private List<DeviceRow> _deviceRows = new();
        private bool _loading;

        /// <summary>Kullanıcı "Çıkış Yap" dediyse true; Program giriş ekranına döner.</summary>
        public bool LoggedOut { get; private set; }

        public MainForm(RoomService rooms, DeviceService devices, UserService users,
            SceneService scenes, ActivityLogService activity, IAiAssistant assistant)
        {
            _scenes = scenes;
            _activity = activity;
            _rooms = rooms;
            _devices = devices;
            _users = users;
            _assistant = assistant;
            InitializeComponent();
            SetIcons();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            ApplyRole();
            LoadRooms();
        }

        /// <summary>Kullanıcı bilgisini yazar; yönetim düğmelerini yalnızca yöneticiye gösterir.</summary>
        private void ApplyRole()
        {
            User? user = Session.CurrentUser;
            barUser.Caption = user is null
                ? "Oturum yok"
                : $"{user.Username} ({(user.IsAdmin ? "Yönetici" : "Kullanıcı")})";
            grpAdmin.Visible = Session.IsAdmin;
        }

        #region Veri yükleme

        private void LoadRooms(int? selectRoomId = null)
        {
            try
            {
                _loading = true;
                List<Room> rooms = _rooms.GetAll();
                var rows = new List<RoomRow> { RoomRow.AllRooms(rooms) };
                rows.AddRange(rooms.Select(RoomRow.FromRoom));

                int keep = selectRoomId ?? (viewRooms.GetFocusedRow() as RoomRow)?.Id ?? 0;
                gridRooms.DataSource = rows;
                int index = Math.Max(0, rows.FindIndex(r => r.Id == keep));
                viewRooms.FocusedRowHandle = viewRooms.GetRowHandle(index);
            }
            catch (Exception ex)
            {
                ShowError("Odalar yüklenemedi", ex);
            }
            finally
            {
                _loading = false;
            }

            LoadDevices();
        }

        private void LoadDevices()
        {
            if (viewRooms.GetFocusedRow() is not RoomRow room)
                return;

            try
            {
                List<Device> devices = room.IsAllRooms ? _devices.GetAll() : _devices.GetByRoom(room.Id);
                _deviceRows = devices.Select(DeviceRow.FromDevice).ToList();
                gridDevices.DataSource = _deviceRows;
                colRoom.Visible = room.IsAllRooms;
                grpDevices.Text = room.IsAllRooms ? "Tüm Cihazlar" : $"{room.RoomName} - Cihazlar";
            }
            catch (Exception ex)
            {
                ShowError("Cihazlar yüklenemedi", ex);
            }

            UpdateStatusBar();
        }

        private void UpdateStatusBar()
        {
            try
            {
                List<Device> all = _devices.GetAll();
                barActive.Caption = $"Açık cihaz: {all.Count(d => d.IsActive)} / {all.Count}";
                barPower.Caption = $"Anlık tüketim: {all.Sum(d => d.EstimatedPowerWatts):0.#} W";
            }
            catch
            {
                barActive.Caption = barPower.Caption = string.Empty;
            }
        }

        #endregion

        #region Oda tablosu

        private void viewRooms_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e)
        {
            if (!_loading)
                LoadDevices();
        }

        #endregion

        #region Cihaz tablosu

        /// <summary>Değer sütununda her satıra kendi aralığına uygun kaydırıcıyı verir.</summary>
        private void viewDevices_CustomRowCellEdit(object? sender, CustomRowCellEditEventArgs e)
        {
            if (e.Column != colValue || viewDevices.GetRow(e.RowHandle) is not DeviceRow row)
                return;

            e.RepositoryItem = row.IsAdjustable ? GetTrackBar(row.MinValue, row.MaxValue) : repoEmpty;
        }

        private RepositoryItemTrackBar GetTrackBar(int min, int max)
        {
            if (_trackBars.TryGetValue((min, max), out RepositoryItemTrackBar? item))
                return item;

            item = new RepositoryItemTrackBar
            {
                Minimum = min,
                Maximum = max,
                TickFrequency = (max - min) >= 50 ? 10 : 1,
                ShowValueToolTip = true,
                // Sürükleme bitince tek seferde kaydetmek için değişiklikleri biraz beklet.
                EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered,
                EditValueChangedDelay = 300
            };
            item.EditValueChanged += (_, _) => viewDevices.PostEditor();
            gridDevices.RepositoryItems.Add(item);
            _trackBars[(min, max)] = item;
            return item;
        }

        private void viewDevices_ShowingEditor(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            // Ayarlanamayan cihazların değer hücresi düzenlenemez.
            if (viewDevices.FocusedColumn == colValue && viewDevices.GetFocusedRow() is DeviceRow { IsAdjustable: false })
                e.Cancel = true;
        }

        private void repoToggle_EditValueChanged(object? sender, EventArgs e)
        {
            // Düğmeye basıldığı anda kaydet (hücreden çıkmayı bekleme).
            viewDevices.PostEditor();
        }

        private void viewDevices_CellValueChanged(object? sender, CellValueChangedEventArgs e)
        {
            if (viewDevices.GetRow(e.RowHandle) is not DeviceRow row)
                return;

            try
            {
                Device updated;
                if (e.Column == colIsOn)
                    updated = _devices.SetPower(row.Id, row.IsOn);
                else if (e.Column == colValue && row.Value.HasValue)
                    updated = _devices.SetValue(row.Id, row.Value.Value);
                else
                    return;

                row.Apply(updated);
            }
            catch (ValidationException ex)
            {
                XtraMessageBox.Show(ex.Message, "Geçersiz değer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ReloadRow(row);
            }
            catch (Exception ex)
            {
                ShowError("Cihaz güncellenemedi", ex);
                ReloadRow(row);
            }

            viewDevices.RefreshRow(e.RowHandle);
            UpdateStatusBar();
        }

        /// <summary>Hata durumunda satırı veritabanındaki gerçek değere geri döndürür.</summary>
        private void ReloadRow(DeviceRow row)
        {
            Device? fresh = _devices.GetAll().FirstOrDefault(d => d.Id == row.Id);
            if (fresh is not null)
                row.Apply(fresh);
        }

        private void viewDevices_RowCellStyle(object? sender, RowCellStyleEventArgs e)
        {
            if (e.Column != colStatus || viewDevices.GetRow(e.RowHandle) is not DeviceRow row)
                return;

            e.Appearance.ForeColor = row.IsOn ? Color.SeaGreen : Color.Gray;
            e.Appearance.FontStyleDelta = row.IsOn ? FontStyle.Bold : FontStyle.Regular;
        }

        #endregion

        #region Ribbon komutları

        private void btnRefresh_ItemClick(object? sender, ItemClickEventArgs e) => LoadRooms();

        private void btnAllOff_ItemClick(object? sender, ItemClickEventArgs e)
        {
            // Kapı kilidi ve kamera güvenlik için açık kalır.
            var keepOn = new HashSet<DeviceType> { DeviceType.DoorLock, DeviceType.Camera };

            if (XtraMessageBox.Show("Kapı kilidi ve kameralar dışındaki tüm cihazlar kapatılsın mı?", "Tümünü Kapat",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                foreach (Device d in _devices.GetAll().Where(d => d.IsActive && !keepOn.Contains(d.Type)))
                    _devices.SetPower(d.Id, false);
            }
            catch (Exception ex)
            {
                ShowError("Cihazlar kapatılamadı", ex);
            }

            LoadRooms();
        }

        private void btnExport_ItemClick(object? sender, ItemClickEventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel dosyası (*.xlsx)|*.xlsx|PDF dosyası (*.pdf)|*.pdf",
                FileName = $"cihazlar_{DateTime.Now:yyyyMMdd_HHmm}"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                if (dialog.FilterIndex == 2)
                    gridDevices.ExportToPdf(dialog.FileName);
                else
                    gridDevices.ExportToXlsx(dialog.FileName);

                XtraMessageBox.Show($"Dosya kaydedildi:\n{dialog.FileName}", "Dışa Aktar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("Dışa aktarma başarısız", ex);
            }
        }

        private void btnRooms_ItemClick(object? sender, ItemClickEventArgs e) =>
            OpenManagement(new RoomManagementForm(_rooms));

        private void btnDevices_ItemClick(object? sender, ItemClickEventArgs e) =>
            OpenManagement(new DeviceManagementForm(_devices, _rooms));

        private void btnUsers_ItemClick(object? sender, ItemClickEventArgs e)
        {
            OpenManagement(new UserManagementForm(_users));
            ApplyRole(); // yönetici kendi rolünü değiştirmiş olabilir
        }

        /// <summary>Bir yönetim ekranını açar; kapanınca değişiklik olduysa ana ekranı yeniler.</summary>
        private void OpenManagement(ManagementFormBase form)
        {
            using (form)
            {
                form.ShowDialog(this);
                if (form.DataChanged)
                    LoadRooms();
            }
        }

        private void btnChangePassword_ItemClick(object? sender, ItemClickEventArgs e)
        {
            using var dialog = new ChangePasswordDialog(_users);
            dialog.ShowDialog(this);
        }

        private void btnScenes_ItemClick(object? sender, ItemClickEventArgs e) =>
            OpenManagement(new SceneManagementForm(_scenes, _devices));

        /// <summary>Açılır menüyü her açılışta güncel senaryolarla doldurur.</summary>
        private void popupScenes_BeforePopup(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            popupScenes.ItemLinks.Clear();
            List<Scene> scenes;
            try
            {
                scenes = _scenes.GetAll();
            }
            catch (Exception ex)
            {
                ShowError("Senaryolar yüklenemedi", ex);
                e.Cancel = true;
                return;
            }

            if (scenes.Count == 0)
            {
                popupScenes.ItemLinks.Add(new BarStaticItem { Caption = "Henüz senaryo yok" });
                return;
            }

            foreach (Scene scene in scenes)
            {
                var item = new BarButtonItem(ribbon.Manager, scene.Name) { Tag = scene.Id, Hint = scene.Description };
                item.ItemClick += (_, args) => RunScene((int)args.Item.Tag);
                popupScenes.ItemLinks.Add(item);
            }
        }

        private void RunScene(int sceneId)
        {
            try
            {
                SceneRunResult result = _scenes.Run(sceneId);
                LoadRooms();
                XtraMessageBox.Show(this, SceneMessages.Summary(result), "Senaryo çalıştırıldı", MessageBoxButtons.OK,
                    result.Failed.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (ValidationException ex)
            {
                XtraMessageBox.Show(this, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowError("Senaryo çalıştırılamadı", ex);
            }
        }

        private void btnLog_ItemClick(object? sender, ItemClickEventArgs e)
        {
            using var form = new ActivityLogForm(_activity);
            form.ShowDialog(this);
        }

        private void btnAssistant_ItemClick(object? sender, ItemClickEventArgs e) => ShowAssistant();

        private async void btnAdvice_ItemClick(object? sender, ItemClickEventArgs e)
        {
            AssistantForm form = ShowAssistant();
            await form.RequestAdviceAsync();
        }

        /// <summary>Asistan penceresini açar (zaten açıksa öne getirir). Ana ekranla birlikte kullanılabilir.</summary>
        private AssistantForm ShowAssistant()
        {
            if (_assistantForm is null || _assistantForm.IsDisposed)
            {
                _assistantForm = new AssistantForm(_assistant);
                _assistantForm.DataChanged += (_, _) => LoadRooms();
                _assistantForm.Show(this);
            }
            else
            {
                _assistantForm.Activate();
            }
            return _assistantForm;
        }

        private void btnLogout_ItemClick(object? sender, ItemClickEventArgs e)
        {
            LoggedOut = true;
            Close();
        }

        #endregion

        private void SetIcons()
        {
            SetSvg(btnRefresh, "svgimages/icon%20builder/actions_refresh.svg");
            SetSvg(btnAllOff, "svgimages/icon%20builder/actions_removecircled.svg");
            SetSvg(btnExport, "svgimages/export/exporttoxlsx.svg");
            SetSvg(btnLogout, "svgimages/xaf/action_exit.svg");
            SetSvg(btnRooms, "svgimages/icon%20builder/actions_home.svg");
            SetSvg(btnDevices, "svgimages/icon%20builder/electronics_tv.svg");
            SetSvg(btnUsers, "svgimages/outlook%20inspired/employees.svg");
            SetSvg(btnChangePassword, "svgimages/icon%20builder/security_key.svg");
            SetSvg(btnAssistant, "svgimages/icon%20builder/actions_comment.svg");
            SetSvg(btnAdvice, "svgimages/icon%20builder/business_idea.svg");
            SetSvg(btnRunScene, "svgimages/xaf/action_debug_start.svg");
            SetSvg(btnScenes, "svgimages/icon%20builder/actions_list.svg");
            SetSvg(btnLog, "svgimages/icon%20builder/actions_clock.svg");
        }

        private static void SetSvg(BarItem item, string path)
        {
            SvgImage? image = DevExpress.Images.ImageResourceCache.Default.GetSvgImage(path);
            if (image is not null)
                item.ImageOptions.SvgImage = image;
            item.RibbonStyle = RibbonItemStyles.Large;
        }

        private void ShowError(string title, Exception ex) =>
            XtraMessageBox.Show(this, $"{title}:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
