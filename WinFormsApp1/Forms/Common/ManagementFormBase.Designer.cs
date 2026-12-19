namespace WinFormsApp1.Forms.Common
{
    partial class ManagementFormBase
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlButtons = new DevExpress.XtraEditors.PanelControl();
            btnAdd = new DevExpress.XtraEditors.SimpleButton();
            btnEdit = new DevExpress.XtraEditors.SimpleButton();
            btnDelete = new DevExpress.XtraEditors.SimpleButton();
            btnClose = new DevExpress.XtraEditors.SimpleButton();
            grid = new DevExpress.XtraGrid.GridControl();
            view = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)pnlButtons).BeginInit();
            pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)view).BeginInit();
            SuspendLayout();
            //
            // pnlButtons
            //
            pnlButtons.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Controls.Add(btnEdit);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnClose);
            pnlButtons.Dock = DockStyle.Top;
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(720, 52);
            //
            // btnAdd
            //
            btnAdd.Location = new Point(12, 10);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 32);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Ekle";
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.Location = new Point(130, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 32);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Düzenle";
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(248, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 32);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Sil";
            btnDelete.Click += btnDelete_Click;
            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(598, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 32);
            btnClose.TabIndex = 3;
            btnClose.Text = "Kapat";
            //
            // grid
            //
            grid.Dock = DockStyle.Fill;
            grid.MainView = view;
            grid.Name = "grid";
            grid.TabIndex = 1;
            grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { view });
            //
            // view
            //
            view.GridControl = grid;
            view.Name = "view";
            view.OptionsBehavior.Editable = false;
            view.OptionsFind.AlwaysVisible = true;
            view.OptionsFind.FindNullPrompt = "Ara...";
            view.OptionsFind.FindMode = DevExpress.XtraEditors.FindMode.Always;
            view.OptionsFind.ShowFindButton = false;
            view.OptionsFind.ShowClearButton = false;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFullFocus;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowIndicator = false;
            view.RowHeight = 30;
            view.FocusedRowChanged += view_FocusedRowChanged;
            view.DoubleClick += view_DoubleClick;
            //
            // ManagementFormBase
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(720, 460);
            Controls.Add(grid);
            Controls.Add(pnlButtons);
            MinimizeBox = false;
            MinimumSize = new Size(600, 360);
            Name = "ManagementFormBase";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Yönetim";
            Load += ManagementFormBase_Load;
            ((System.ComponentModel.ISupportInitialize)pnlButtons).EndInit();
            pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)view).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlButtons;
        protected DevExpress.XtraEditors.SimpleButton btnAdd;
        protected DevExpress.XtraEditors.SimpleButton btnEdit;
        protected DevExpress.XtraEditors.SimpleButton btnDelete;
        private DevExpress.XtraEditors.SimpleButton btnClose;
        protected DevExpress.XtraGrid.GridControl grid;
        protected DevExpress.XtraGrid.Views.Grid.GridView view;
    }
}
