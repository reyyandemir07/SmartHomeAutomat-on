using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using WinFormsApp1.Forms.Common;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1.Forms.Scenes
{
    /// <summary>Senaryo tablosunda bir satır.</summary>
    public class SceneRow
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int StepCount { get; init; }
        public string Steps { get; init; } = string.Empty;

        public static SceneRow FromScene(Scene scene) => new()
        {
            Id = scene.Id,
            Name = scene.Name,
            Description = scene.Description,
            StepCount = scene.Actions.Count,
            Steps = string.Join(", ", scene.Actions.Select(a => a.Describe()))
        };
    }

    /// <summary>
    /// Senaryoları listeleme ve çalıştırma ekranı. Herkes senaryo çalıştırabilir;
    /// ekleme, düzenleme ve silme yalnızca yöneticiye açıktır.
    /// </summary>
    public class SceneManagementForm : ManagementFormBase
    {
        private readonly SceneService _scenes;
        private readonly DeviceService _devices;

        public SceneManagementForm(SceneService scenes, DeviceService devices)
        {
            _scenes = scenes;
            _devices = devices;
            Text = "Senaryolar";
            Width = 1000;
            AddToolbarButton("Çalıştır", row => RunScene((SceneRow)row!));
        }

        protected override bool AllowEditing => Session.IsAdmin;

        protected override System.Collections.IList LoadRows() =>
            _scenes.GetAll().Select(SceneRow.FromScene).ToList();

        protected override void ConfigureColumns(GridView v)
        {
            v.Columns[nameof(SceneRow.Id)].Visible = false;
            v.Columns[nameof(SceneRow.Name)].Caption = "Senaryo";
            v.Columns[nameof(SceneRow.Name)].MinWidth = 120;
            v.Columns[nameof(SceneRow.Description)].Caption = "Açıklama";
            v.Columns[nameof(SceneRow.Description)].MinWidth = 220;
            v.Columns[nameof(SceneRow.Description)].MaxWidth = 300;
            v.Columns[nameof(SceneRow.StepCount)].Caption = "Adım";
            v.Columns[nameof(SceneRow.StepCount)].MinWidth = 55;
            v.Columns[nameof(SceneRow.Steps)].Caption = "Yapılacaklar";
            v.Columns[nameof(SceneRow.Steps)].MaxWidth = 600;
        }

        protected override bool AddItem()
        {
            using var dialog = new SceneEditDialog(_scenes, _devices.GetAll(), null);
            return dialog.ShowDialog(this) == DialogResult.OK;
        }

        protected override bool EditItem(object row)
        {
            Scene? scene = _scenes.GetAll().FirstOrDefault(s => s.Id == ((SceneRow)row).Id);
            if (scene is null)
                throw new ValidationException("Senaryo bulunamadı.");
            using var dialog = new SceneEditDialog(_scenes, _devices.GetAll(), scene);
            return dialog.ShowDialog(this) == DialogResult.OK;
        }

        protected override void DeleteItem(object row) => _scenes.Delete(((SceneRow)row).Id);

        protected override string DeleteConfirmText(object row) => $"\"{((SceneRow)row).Name}\" senaryosu silinsin mi?";

        private bool RunScene(SceneRow row)
        {
            SceneRunResult result = _scenes.Run(row.Id);
            XtraMessageBox.Show(this, SceneMessages.Summary(result), "Senaryo çalıştırıldı",
                MessageBoxButtons.OK, result.Failed.Count == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            return true; // cihazlar değişti: ana ekran yenilensin
        }
    }

    /// <summary>Senaryo sonucunu kullanıcıya gösterilecek metne çevirir (ana ekran da kullanır).</summary>
    public static class SceneMessages
    {
        public static string Summary(SceneRunResult result)
        {
            string text = $"\"{result.SceneName}\": {result.Applied.Count} cihaz ayarlandı.";
            if (result.Applied.Count > 0)
                text += "\n\n" + string.Join("\n", result.Applied.Select(a => "• " + a));
            if (result.Failed.Count > 0)
                text += "\n\nUygulanamayanlar:\n" + string.Join("\n", result.Failed.Select(f => "• " + f));
            return text;
        }
    }
}
