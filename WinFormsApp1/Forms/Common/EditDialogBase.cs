using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using WinFormsApp1.Models;

namespace WinFormsApp1.Forms.Common
{
    /// <summary>
    /// Ekle/Düzenle pencerelerinin ortak atası. Alanlar <see cref="AddField{TEditor}"/> ile eklenir,
    /// kaydetme işi alt sınıfın <see cref="Save"/> metodundadır. Doğrulama hatası olursa pencere açık kalır.
    /// </summary>
    public partial class EditDialogBase : XtraForm
    {
        private const int FieldHeight = 62;
        private const int ChromeHeight = 120;

        private int _fieldCount;

        public EditDialogBase()
        {
            InitializeComponent();
        }

        /// <summary>Formun alt sınıfı kaydetme işini burada yapar; hatada ValidationException fırlatır.</summary>
        protected virtual void Save() { }

        /// <summary>Başlığı üstte olan bir alan ekler ve editörü geri döndürür (generic metot).</summary>
        protected TEditor AddField<TEditor>(string caption, TEditor editor) where TEditor : BaseEdit
        {
            editor.Name = $"field{_fieldCount}";
            LayoutControlItem item = layout.Root.AddItem(caption, editor);
            item.TextLocation = DevExpress.Utils.Locations.Top;
            _fieldCount++;
            ClientSize = new Size(ClientSize.Width, ChromeHeight + _fieldCount * FieldHeight);
            return editor;
        }

        /// <summary>Alanın görünürlüğünü değiştirir (örn. yalnızca bazı cihaz türlerinde değer alanı).</summary>
        protected void SetFieldVisible(Control editor, bool visible)
        {
            LayoutControlItem? item = layout.GetItemByControl(editor);
            if (item is not null)
                item.Visibility = visible ? LayoutVisibility.Always : LayoutVisibility.Never;
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            try
            {
                Save();
                DialogResult = DialogResult.OK;
                Close();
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
                XtraMessageBox.Show(this, $"Kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
