using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms
{
    /// <summary>Günlük tablosunda bir satır.</summary>
    public class ActivityRow
    {
        public DateTime Timestamp { get; init; }
        public string Username { get; init; } = string.Empty;
        public string Category { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;

        public static ActivityRow FromLog(ActivityLog log) => new()
        {
            Timestamp = log.Timestamp,
            Username = log.Username,
            Category = log.Category.DisplayName(),
            Message = log.Message
        };
    }

    /// <summary>
    /// Aktivite günlüğü: tarih aralığı, tür ve metinle filtrelenir; Excel veya PDF olarak dışa aktarılır.
    /// Yönetici eski kayıtları temizleyebilir.
    /// </summary>
    public class ActivityLogForm : XtraForm
    {
        private readonly ActivityLogService _logs;

        private readonly DateEdit _dtFrom = new();
        private readonly DateEdit _dtTo = new();
        private readonly ImageComboBoxEdit _cmbCategory = new();
        private readonly TextEdit _txtSearch = new();
        private readonly SimpleButton _btnFilter = new() { Text = "Filtrele" };
        private readonly SimpleButton _btnExcel = new() { Text = "Excel" };
        private readonly SimpleButton _btnPdf = new() { Text = "PDF" };
        private readonly SimpleButton _btnPurge = new() { Text = "Eski Kayıtları Sil" };
        private readonly GridControl _grid = new();
        private readonly GridView _view;
        private readonly LabelControl _lblCount = new();

        public ActivityLogForm(ActivityLogService logs)
        {
            _logs = logs;
            _view = new GridView(_grid);
            BuildLayout();
            Load += (_, _) => Reload();
        }

        private void BuildLayout()
        {
            Text = "Aktivite Günlüğü";
            Size = new Size(1180, 620);
            MinimumSize = new Size(800, 400);
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;

            _dtFrom.DateTime = DateTime.Today.AddDays(-7);
            _dtTo.DateTime = DateTime.Today;

            _cmbCategory.Properties.Items.Add(new ImageComboBoxItem("Tümü", null));
            foreach (ActivityCategory c in Enum.GetValues<ActivityCategory>())
                _cmbCategory.Properties.Items.Add(new ImageComboBoxItem(c.DisplayName(), c));
            _cmbCategory.SelectedIndex = 0;

            _txtSearch.Properties.NullValuePrompt = "Mesaj veya kullanıcı ara...";
            _txtSearch.Properties.ShowNullValuePromptWhenFocused = true;
            _txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Reload(); } };

            _btnFilter.Click += (_, _) => Reload();
            _btnExcel.Click += (_, _) => Export(pdf: false);
            _btnPdf.Click += (_, _) => Export(pdf: true);
            _btnPurge.Click += (_, _) => Purge();
            _btnPurge.Visible = Session.IsAdmin;

            var filters = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(8, 8, 8, 0), WrapContents = false };
            Control Label(string text) => new LabelControl { Text = text, Padding = new Padding(0, 6, 0, 0) };
            _dtFrom.Width = _dtTo.Width = 135;
            _cmbCategory.Width = 120;
            _txtSearch.Width = 190;
            foreach (SimpleButton b in new[] { _btnFilter, _btnExcel, _btnPdf }) b.Width = 80;
            _btnPurge.Width = 140;
            filters.Controls.AddRange(new[]
            {
                Label("Başlangıç"), _dtFrom, Label("Bitiş"), _dtTo, Label("Tür"), _cmbCategory,
                _txtSearch, _btnFilter, _btnExcel, _btnPdf, _btnPurge
            });

            _grid.MainView = _view;
            _grid.Dock = DockStyle.Fill;
            _view.OptionsBehavior.Editable = false;
            _view.OptionsView.ShowGroupPanel = false;
            _view.OptionsView.ShowIndicator = false;
            _view.OptionsSelection.EnableAppearanceFocusedCell = false;
            _view.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
            _view.RowHeight = 28;

            _lblCount.Dock = DockStyle.Bottom;
            _lblCount.Padding = new Padding(10, 6, 0, 6);
            _lblCount.AutoSizeMode = LabelAutoSizeMode.None;
            _lblCount.Height = 30;

            Controls.Add(_grid);
            Controls.Add(_lblCount);
            Controls.Add(filters);
        }

        private bool _columnsReady;

        private void Reload()
        {
            try
            {
                var filter = new ActivityFilter(_dtFrom.DateTime, _dtTo.DateTime,
                    _cmbCategory.EditValue as ActivityCategory?, _txtSearch.Text);
                List<ActivityRow> rows = _logs.Get(filter).Select(ActivityRow.FromLog).ToList();
                if (!_columnsReady)
                    ConfigureColumns(); // veri bağlanmadan önce: aksi halde tablo sütunları kendisi üretir
                _grid.DataSource = rows;
                _lblCount.Text = rows.Count >= ActivityLogService.MaxRows
                    ? $"İlk {rows.Count} kayıt gösteriliyor; aralığı daraltın."
                    : $"{rows.Count} kayıt";
            }
            catch (ValidationException ex)
            {
                XtraMessageBox.Show(this, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Günlük yüklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureColumns()
        {
            var time = _view.Columns.AddVisible(nameof(ActivityRow.Timestamp), "Zaman");
            time.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            time.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm:ss";
            time.Width = 150;
            _view.Columns.AddVisible(nameof(ActivityRow.Username), "Kullanıcı").Width = 110;
            _view.Columns.AddVisible(nameof(ActivityRow.Category), "Tür").Width = 90;
            _view.Columns.AddVisible(nameof(ActivityRow.Message), "İşlem").Width = 560;
            _columnsReady = true;
        }

        private void Export(bool pdf)
        {
            if (_view.RowCount == 0)
            {
                XtraMessageBox.Show(this, "Dışa aktarılacak kayıt yok.", "Dışa Aktar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = pdf ? "PDF dosyası (*.pdf)|*.pdf" : "Excel dosyası (*.xlsx)|*.xlsx",
                FileName = $"gunluk_{DateTime.Now:yyyyMMdd_HHmm}"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                if (pdf)
                    _grid.ExportToPdf(dialog.FileName);
                else
                    _grid.ExportToXlsx(dialog.FileName);
                XtraMessageBox.Show(this, $"Dosya kaydedildi:\n{dialog.FileName}", "Dışa Aktar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Dışa aktarma başarısız:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Purge()
        {
            DateTime limit = DateTime.Today.AddDays(-30);
            if (XtraMessageBox.Show(this, $"{limit:dd.MM.yyyy} tarihinden eski tüm günlük kayıtları kalıcı olarak silinsin mi?",
                    "Eski kayıtları sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            try
            {
                int count = _logs.DeleteOlderThan(limit);
                XtraMessageBox.Show(this, $"{count} kayıt silindi.", "Eski kayıtları sil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Reload();
            }
            catch (UnauthorizedAccessException ex)
            {
                XtraMessageBox.Show(this, ex.Message, "Yetki yok", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Silinemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
