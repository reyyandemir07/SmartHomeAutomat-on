using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using WinFormsApp1.Models;

namespace WinFormsApp1.Forms.Common
{
    /// <summary>
    /// Yönetim ekranlarının ortak atası: kayıt tablosu ve Ekle / Düzenle / Sil düğmeleri.
    /// Alt sınıflar yalnızca veriyi yükleme ve işlemleri yapma kısmını ezer (override);
    /// hata yönetimi, onay soruları ve tabloyu yenileme burada tek yerde yapılır.
    /// </summary>
    public partial class ManagementFormBase : XtraForm
    {
        /// <summary>Form açıkken bir kayıt eklendi, değişti veya silindiyse true.</summary>
        public bool DataChanged { get; private set; }

        public ManagementFormBase()
        {
            InitializeComponent();
        }

        #region Alt sınıfların ezeceği üyeler

        /// <summary>Tabloda gösterilecek kayıtlar.</summary>
        protected virtual System.Collections.IList LoadRows() => new List<object>();

        /// <summary>Tablo sütunlarını ayarlar (başlık, genişlik, biçim).</summary>
        protected virtual void ConfigureColumns(GridView view) { }

        /// <summary>Yeni kayıt ekler; kullanıcı vazgeçerse false döner.</summary>
        protected virtual bool AddItem() => false;

        /// <summary>Seçili kaydı düzenler; kullanıcı vazgeçerse false döner.</summary>
        protected virtual bool EditItem(object row) => false;

        /// <summary>Seçili kaydı siler.</summary>
        protected virtual void DeleteItem(object row) { }

        /// <summary>Silme onayında gösterilecek metin.</summary>
        protected virtual string DeleteConfirmText(object row) => "Seçili kayıt silinsin mi?";

        /// <summary>Düzenle/Sil düğmeleri bu kayıt için kullanılabilir mi?</summary>
        protected virtual bool CanModify(object row) => true;

        /// <summary>false ise Ekle/Düzenle/Sil gizlenir (ör. yönetici olmayan kullanıcı yalnızca görüntüler).</summary>
        protected virtual bool AllowEditing => true;

        #endregion

        private readonly List<(SimpleButton Button, bool NeedsRow)> _extraButtons = new();

        /// <summary>
        /// Araç çubuğuna ek bir düğme ekler (ör. "Çalıştır"). İşlem yine ortak hata yönetiminden geçer;
        /// <paramref name="action"/> true dönerse tablo yenilenir.
        /// </summary>
        protected SimpleButton AddToolbarButton(string text, Func<object?, bool> action, bool needsRow = true)
        {
            var button = new SimpleButton { Text = text, Size = btnAdd.Size };
            button.Click += (_, _) =>
            {
                object? row = view.GetFocusedRow();
                if (needsRow && row is null)
                    return;
                Run(() => action(row));
            };
            pnlButtons.Controls.Add(button);
            _extraButtons.Add((button, needsRow));
            return button;
        }

        /// <summary>Görünen düğmeleri soldan sağa dizer.</summary>
        private void ArrangeButtons()
        {
            btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = AllowEditing;
            int x = btnAdd.Left;
            foreach (SimpleButton b in new[] { btnAdd, btnEdit, btnDelete }.Where(b => b.Visible)
                         .Concat(_extraButtons.Select(e => e.Button)))
            {
                b.Location = new Point(x, btnAdd.Top);
                x += b.Width + 8;
            }
        }

        private void ManagementFormBase_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
                return;

            ArrangeButtons();
            RefreshRows();
            view.PopulateColumns();
            ConfigureColumns(view);
            view.BestFitColumns();
            UpdateButtons();
        }

        protected void RefreshRows()
        {
            int focused = view.FocusedRowHandle;
            try
            {
                grid.DataSource = LoadRows();
                if (focused >= 0)
                    view.FocusedRowHandle = Math.Min(focused, view.RowCount - 1);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Kayıtlar yüklenemedi:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            UpdateButtons();
        }

        /// <summary>Bir işlemi çalıştırır; hataları kullanıcıya uygun mesajla gösterir, başarılıysa tabloyu yeniler.</summary>
        private void Run(Func<bool> action)
        {
            try
            {
                if (!action())
                    return;
                DataChanged = true;
                RefreshRows();
            }
            catch (ValidationException ex)
            {
                XtraMessageBox.Show(this, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                XtraMessageBox.Show(this, ex.Message, "Yetki yok", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Beklenmeyen bir hata oluştu:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateButtons()
        {
            object? row = view.GetFocusedRow();
            bool canModify = row is not null && CanModify(row);
            btnEdit.Enabled = canModify;
            btnDelete.Enabled = canModify;
            foreach (var (button, needsRow) in _extraButtons)
                button.Enabled = !needsRow || row is not null;
        }

        private void btnAdd_Click(object? sender, EventArgs e) => Run(AddItem);

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            if (!AllowEditing)
                return;
            if (view.GetFocusedRow() is { } row && CanModify(row))
                Run(() => EditItem(row));
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (view.GetFocusedRow() is not { } row || !CanModify(row))
                return;

            if (XtraMessageBox.Show(this, DeleteConfirmText(row), "Silme onayı",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            Run(() => { DeleteItem(row); return true; });
        }

        private void view_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) => UpdateButtons();

        private void view_DoubleClick(object? sender, EventArgs e)
        {
            if (view.FocusedRowHandle >= 0)
                btnEdit_Click(sender, e);
        }
    }
}
