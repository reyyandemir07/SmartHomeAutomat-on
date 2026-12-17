namespace WinFormsApp1.Forms
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnRefresh = new DevExpress.XtraBars.BarButtonItem();
            btnAllOff = new DevExpress.XtraBars.BarButtonItem();
            btnExport = new DevExpress.XtraBars.BarButtonItem();
            btnLogout = new DevExpress.XtraBars.BarButtonItem();
            skinGallery = new DevExpress.XtraBars.SkinRibbonGalleryBarItem();
            barUser = new DevExpress.XtraBars.BarStaticItem();
            barActive = new DevExpress.XtraBars.BarStaticItem();
            barPower = new DevExpress.XtraBars.BarStaticItem();
            btnRooms = new DevExpress.XtraBars.BarButtonItem();
            btnDevices = new DevExpress.XtraBars.BarButtonItem();
            btnUsers = new DevExpress.XtraBars.BarButtonItem();
            btnChangePassword = new DevExpress.XtraBars.BarButtonItem();
            btnAssistant = new DevExpress.XtraBars.BarButtonItem();
            btnAdvice = new DevExpress.XtraBars.BarButtonItem();
            btnScenes = new DevExpress.XtraBars.BarButtonItem();
            btnRunScene = new DevExpress.XtraBars.BarButtonItem();
            btnLog = new DevExpress.XtraBars.BarButtonItem();
            popupScenes = new DevExpress.XtraBars.PopupMenu(components);
            pageHome = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpControl = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpAdmin = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpReport = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpAi = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpScenes = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpAccount = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            pageView = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpSkins = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            statusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            split = new DevExpress.XtraEditors.SplitContainerControl();
            grpRooms = new DevExpress.XtraEditors.GroupControl();
            gridRooms = new DevExpress.XtraGrid.GridControl();
            viewRooms = new DevExpress.XtraGrid.Views.Grid.GridView();
            colRoomName = new DevExpress.XtraGrid.Columns.GridColumn();
            colFloor = new DevExpress.XtraGrid.Columns.GridColumn();
            colDeviceCount = new DevExpress.XtraGrid.Columns.GridColumn();
            grpDevices = new DevExpress.XtraEditors.GroupControl();
            gridDevices = new DevExpress.XtraGrid.GridControl();
            viewDevices = new DevExpress.XtraGrid.Views.Grid.GridView();
            colName = new DevExpress.XtraGrid.Columns.GridColumn();
            colType = new DevExpress.XtraGrid.Columns.GridColumn();
            colRoom = new DevExpress.XtraGrid.Columns.GridColumn();
            colIsOn = new DevExpress.XtraGrid.Columns.GridColumn();
            colValue = new DevExpress.XtraGrid.Columns.GridColumn();
            colStatus = new DevExpress.XtraGrid.Columns.GridColumn();
            colPower = new DevExpress.XtraGrid.Columns.GridColumn();
            repoToggle = new DevExpress.XtraEditors.Repository.RepositoryItemToggleSwitch();
            repoEmpty = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpRooms).BeginInit();
            grpRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRooms).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewRooms).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpDevices).BeginInit();
            grpDevices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDevices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewDevices).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoToggle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)repoEmpty).BeginInit();
            SuspendLayout();
            //
            // ribbon
            //
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
                ribbon.ExpandCollapseItem, btnRefresh, btnAllOff, btnExport, btnLogout, skinGallery, barUser, barActive, barPower,
                btnRooms, btnDevices, btnUsers, btnChangePassword, btnAssistant, btnAdvice, btnScenes, btnRunScene, btnLog });
            ribbon.Location = new Point(0, 0);
            ribbon.MaxItemId = 18;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { pageHome, pageView });
            ribbon.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2019;
            ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbon.ShowToolbarCustomizeItem = false;
            ribbon.StatusBar = statusBar;
            ribbon.Toolbar.ShowCustomizeItem = false;
            //
            // btnRefresh
            //
            btnRefresh.Caption = "Yenile";
            btnRefresh.Id = 1;
            btnRefresh.Name = "btnRefresh";
            btnRefresh.ItemShortcut = new DevExpress.XtraBars.BarShortcut(Keys.F5);
            btnRefresh.ItemClick += btnRefresh_ItemClick;
            //
            // btnAllOff
            //
            btnAllOff.Caption = "Tümünü Kapat";
            btnAllOff.Id = 2;
            btnAllOff.Name = "btnAllOff";
            btnAllOff.ItemClick += btnAllOff_ItemClick;
            //
            // btnExport
            //
            btnExport.Caption = "Dışa Aktar";
            btnExport.Id = 3;
            btnExport.Name = "btnExport";
            btnExport.ItemClick += btnExport_ItemClick;
            //
            // btnLogout
            //
            btnLogout.Caption = "Çıkış Yap";
            btnLogout.Id = 4;
            btnLogout.Name = "btnLogout";
            btnLogout.ItemClick += btnLogout_ItemClick;
            //
            // skinGallery
            //
            skinGallery.Caption = "Tema";
            skinGallery.Id = 5;
            skinGallery.Name = "skinGallery";
            //
            // barUser / barActive / barPower
            //
            barUser.Id = 6;
            barUser.Name = "barUser";
            barActive.Id = 7;
            barActive.Name = "barActive";
            barPower.Id = 8;
            barPower.Name = "barPower";
            //
            // btnRooms
            //
            btnRooms.Caption = "Odalar";
            btnRooms.Id = 9;
            btnRooms.Name = "btnRooms";
            btnRooms.ItemClick += btnRooms_ItemClick;
            //
            // btnDevices
            //
            btnDevices.Caption = "Cihazlar";
            btnDevices.Id = 10;
            btnDevices.Name = "btnDevices";
            btnDevices.ItemClick += btnDevices_ItemClick;
            //
            // btnUsers
            //
            btnUsers.Caption = "Kullanıcılar";
            btnUsers.Id = 11;
            btnUsers.Name = "btnUsers";
            btnUsers.ItemClick += btnUsers_ItemClick;
            //
            // btnChangePassword
            //
            btnChangePassword.Caption = "Şifre Değiştir";
            btnChangePassword.Id = 12;
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.ItemClick += btnChangePassword_ItemClick;
            //
            // btnAssistant
            //
            btnAssistant.Caption = "Akıllı Asistan";
            btnAssistant.Id = 13;
            btnAssistant.Name = "btnAssistant";
            btnAssistant.ItemShortcut = new DevExpress.XtraBars.BarShortcut(Keys.F2);
            btnAssistant.ItemClick += btnAssistant_ItemClick;
            //
            // btnAdvice
            //
            btnAdvice.Caption = "Enerji Önerisi";
            btnAdvice.Id = 14;
            btnAdvice.Name = "btnAdvice";
            btnAdvice.ItemClick += btnAdvice_ItemClick;
            //
            // btnScenes
            //
            btnScenes.Caption = "Senaryolar";
            btnScenes.Id = 15;
            btnScenes.Name = "btnScenes";
            btnScenes.ItemClick += btnScenes_ItemClick;
            //
            // btnRunScene
            //
            btnRunScene.ActAsDropDown = true;
            btnRunScene.ButtonStyle = DevExpress.XtraBars.BarButtonStyle.DropDown;
            btnRunScene.Caption = "Senaryo Çalıştır";
            btnRunScene.DropDownControl = popupScenes;
            btnRunScene.Id = 16;
            btnRunScene.Name = "btnRunScene";
            //
            // popupScenes
            //
            popupScenes.Name = "popupScenes";
            popupScenes.Ribbon = ribbon;
            popupScenes.BeforePopup += popupScenes_BeforePopup;
            //
            // btnLog
            //
            btnLog.Caption = "Günlük";
            btnLog.Id = 17;
            btnLog.Name = "btnLog";
            btnLog.ItemClick += btnLog_ItemClick;
            //
            // pageHome
            //
            pageHome.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpControl, grpScenes, grpAi, grpAdmin, grpReport, grpAccount });
            pageHome.Name = "pageHome";
            pageHome.Text = "Ana Sayfa";
            //
            // grpControl
            //
            grpControl.ItemLinks.Add(btnRefresh);
            grpControl.ItemLinks.Add(btnAllOff);
            grpControl.Name = "grpControl";
            grpControl.Text = "Kontrol";
            //
            // grpScenes
            //
            grpScenes.ItemLinks.Add(btnRunScene);
            grpScenes.ItemLinks.Add(btnScenes);
            grpScenes.Name = "grpScenes";
            grpScenes.Text = "Senaryolar";
            //
            // grpAi
            //
            grpAi.ItemLinks.Add(btnAssistant);
            grpAi.ItemLinks.Add(btnAdvice);
            grpAi.Name = "grpAi";
            grpAi.Text = "Yapay Zekâ";
            //
            // grpAdmin
            //
            grpAdmin.ItemLinks.Add(btnRooms);
            grpAdmin.ItemLinks.Add(btnDevices);
            grpAdmin.ItemLinks.Add(btnUsers);
            grpAdmin.Name = "grpAdmin";
            grpAdmin.Text = "Yönetim";
            //
            // grpReport
            //
            grpReport.ItemLinks.Add(btnExport);
            grpReport.ItemLinks.Add(btnLog);
            grpReport.Name = "grpReport";
            grpReport.Text = "Rapor";
            //
            // grpAccount
            //
            grpAccount.ItemLinks.Add(btnChangePassword);
            grpAccount.ItemLinks.Add(btnLogout);
            grpAccount.Name = "grpAccount";
            grpAccount.Text = "Hesap";
            //
            // pageView
            //
            pageView.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpSkins });
            pageView.Name = "pageView";
            pageView.Text = "Görünüm";
            //
            // grpSkins
            //
            grpSkins.ItemLinks.Add(skinGallery);
            grpSkins.Name = "grpSkins";
            grpSkins.Text = "Tema";
            //
            // statusBar
            //
            statusBar.ItemLinks.Add(barUser);
            statusBar.ItemLinks.Add(barActive, true);
            statusBar.ItemLinks.Add(barPower, true);
            statusBar.Name = "statusBar";
            statusBar.Ribbon = ribbon;
            //
            // split
            //
            split.Dock = DockStyle.Fill;
            split.Name = "split";
            split.Padding = new Padding(8);
            split.Panel1.Controls.Add(grpRooms);
            split.Panel1.Text = "Panel1";
            split.Panel2.Controls.Add(grpDevices);
            split.Panel2.Text = "Panel2";
            split.SplitterPosition = 300;
            //
            // grpRooms
            //
            grpRooms.Controls.Add(gridRooms);
            grpRooms.Dock = DockStyle.Fill;
            grpRooms.Name = "grpRooms";
            grpRooms.Text = "Odalar";
            //
            // gridRooms
            //
            gridRooms.Dock = DockStyle.Fill;
            gridRooms.MainView = viewRooms;
            gridRooms.Name = "gridRooms";
            gridRooms.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewRooms });
            //
            // viewRooms
            //
            viewRooms.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colRoomName, colFloor, colDeviceCount });
            viewRooms.GridControl = gridRooms;
            viewRooms.Name = "viewRooms";
            viewRooms.OptionsBehavior.Editable = false;
            viewRooms.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewRooms.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFullFocus;
            viewRooms.OptionsView.ShowGroupPanel = false;
            viewRooms.OptionsView.ShowIndicator = false;
            viewRooms.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            viewRooms.RowHeight = 32;
            viewRooms.FocusedRowChanged += viewRooms_FocusedRowChanged;
            //
            // colRoomName
            //
            colRoomName.Caption = "Oda";
            colRoomName.FieldName = "RoomName";
            colRoomName.Name = "colRoomName";
            colRoomName.Visible = true;
            colRoomName.VisibleIndex = 0;
            colRoomName.Width = 130;
            //
            // colFloor
            //
            colFloor.Caption = "Kat";
            colFloor.FieldName = "Floor";
            colFloor.Name = "colFloor";
            colFloor.Visible = true;
            colFloor.VisibleIndex = 1;
            colFloor.Width = 90;
            //
            // colDeviceCount
            //
            colDeviceCount.Caption = "Cihaz";
            colDeviceCount.FieldName = "DeviceCount";
            colDeviceCount.Name = "colDeviceCount";
            colDeviceCount.Visible = true;
            colDeviceCount.VisibleIndex = 2;
            colDeviceCount.Width = 55;
            //
            // grpDevices
            //
            grpDevices.Controls.Add(gridDevices);
            grpDevices.Dock = DockStyle.Fill;
            grpDevices.Name = "grpDevices";
            grpDevices.Text = "Cihazlar";
            //
            // gridDevices
            //
            gridDevices.Dock = DockStyle.Fill;
            gridDevices.MainView = viewDevices;
            gridDevices.Name = "gridDevices";
            gridDevices.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] { repoToggle, repoEmpty });
            gridDevices.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewDevices });
            //
            // viewDevices
            //
            viewDevices.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                colName, colType, colRoom, colIsOn, colValue, colStatus, colPower });
            viewDevices.GridControl = gridDevices;
            viewDevices.Name = "viewDevices";
            viewDevices.OptionsSelection.EnableAppearanceFocusedCell = false;
            viewDevices.OptionsView.ShowGroupPanel = false;
            viewDevices.OptionsView.ShowIndicator = false;
            viewDevices.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            viewDevices.OptionsView.ShowFooter = true;
            viewDevices.RowHeight = 40;
            viewDevices.CustomRowCellEdit += viewDevices_CustomRowCellEdit;
            viewDevices.ShowingEditor += viewDevices_ShowingEditor;
            viewDevices.CellValueChanged += viewDevices_CellValueChanged;
            viewDevices.RowCellStyle += viewDevices_RowCellStyle;
            //
            // colName
            //
            colName.Caption = "Cihaz";
            colName.FieldName = "DeviceName";
            colName.Name = "colName";
            colName.OptionsColumn.AllowEdit = false;
            colName.Visible = true;
            colName.VisibleIndex = 0;
            colName.Width = 170;
            colName.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
                new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "DeviceName", "{0} cihaz") });
            //
            // colType
            //
            colType.Caption = "Tür";
            colType.FieldName = "TypeName";
            colType.Name = "colType";
            colType.OptionsColumn.AllowEdit = false;
            colType.Visible = true;
            colType.VisibleIndex = 1;
            colType.Width = 100;
            //
            // colRoom
            //
            colRoom.Caption = "Oda";
            colRoom.FieldName = "RoomName";
            colRoom.Name = "colRoom";
            colRoom.OptionsColumn.AllowEdit = false;
            colRoom.Visible = true;
            colRoom.VisibleIndex = 2;
            colRoom.Width = 100;
            //
            // colIsOn
            //
            colIsOn.Caption = "Aç / Kapat";
            colIsOn.ColumnEdit = repoToggle;
            colIsOn.FieldName = "IsOn";
            colIsOn.Name = "colIsOn";
            colIsOn.Visible = true;
            colIsOn.VisibleIndex = 3;
            colIsOn.Width = 100;
            //
            // colValue
            //
            colValue.Caption = "Ayar";
            colValue.FieldName = "Value";
            colValue.Name = "colValue";
            colValue.Visible = true;
            colValue.VisibleIndex = 4;
            colValue.Width = 160;
            //
            // colStatus
            //
            colStatus.Caption = "Durum";
            colStatus.FieldName = "StatusText";
            colStatus.Name = "colStatus";
            colStatus.OptionsColumn.AllowEdit = false;
            colStatus.Visible = true;
            colStatus.VisibleIndex = 5;
            colStatus.Width = 130;
            //
            // colPower
            //
            colPower.Caption = "Tüketim";
            colPower.DisplayFormat.FormatString = "0.# W";
            colPower.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colPower.FieldName = "PowerWatts";
            colPower.Name = "colPower";
            colPower.OptionsColumn.AllowEdit = false;
            colPower.Visible = true;
            colPower.VisibleIndex = 6;
            colPower.Width = 90;
            colPower.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
                new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "PowerWatts", "{0:0.#} W") });
            //
            // repoToggle
            //
            repoToggle.Name = "repoToggle";
            repoToggle.OffText = "Kapalı";
            repoToggle.OnText = "Açık";
            repoToggle.EditValueChanged += repoToggle_EditValueChanged;
            //
            // repoEmpty
            //
            repoEmpty.Name = "repoEmpty";
            repoEmpty.ReadOnly = true;
            repoEmpty.NullText = "—";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 680);
            Controls.Add(split);
            Controls.Add(statusBar);
            Controls.Add(ribbon);
            MinimumSize = new Size(900, 520);
            Name = "MainForm";
            Ribbon = ribbon;
            StartPosition = FormStartPosition.CenterScreen;
            StatusBar = statusBar;
            Text = "Akıllı Ev Otomasyonu";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpRooms).EndInit();
            grpRooms.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridRooms).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewRooms).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpDevices).EndInit();
            grpDevices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridDevices).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewDevices).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoToggle).EndInit();
            ((System.ComponentModel.ISupportInitialize)repoEmpty).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.BarButtonItem btnRefresh;
        private DevExpress.XtraBars.BarButtonItem btnAllOff;
        private DevExpress.XtraBars.BarButtonItem btnExport;
        private DevExpress.XtraBars.BarButtonItem btnLogout;
        private DevExpress.XtraBars.SkinRibbonGalleryBarItem skinGallery;
        private DevExpress.XtraBars.BarStaticItem barUser;
        private DevExpress.XtraBars.BarStaticItem barActive;
        private DevExpress.XtraBars.BarStaticItem barPower;
        private DevExpress.XtraBars.Ribbon.RibbonPage pageHome;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpControl;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpAdmin;
        private DevExpress.XtraBars.BarButtonItem btnRooms;
        private DevExpress.XtraBars.BarButtonItem btnDevices;
        private DevExpress.XtraBars.BarButtonItem btnUsers;
        private DevExpress.XtraBars.BarButtonItem btnChangePassword;
        private DevExpress.XtraBars.BarButtonItem btnAssistant;
        private DevExpress.XtraBars.BarButtonItem btnAdvice;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpAi;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpScenes;
        private DevExpress.XtraBars.BarButtonItem btnScenes;
        private DevExpress.XtraBars.BarButtonItem btnRunScene;
        private DevExpress.XtraBars.BarButtonItem btnLog;
        private DevExpress.XtraBars.PopupMenu popupScenes;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpReport;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpAccount;
        private DevExpress.XtraBars.Ribbon.RibbonPage pageView;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpSkins;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar statusBar;
        private DevExpress.XtraEditors.SplitContainerControl split;
        private DevExpress.XtraEditors.GroupControl grpRooms;
        private DevExpress.XtraGrid.GridControl gridRooms;
        private DevExpress.XtraGrid.Views.Grid.GridView viewRooms;
        private DevExpress.XtraGrid.Columns.GridColumn colRoomName;
        private DevExpress.XtraGrid.Columns.GridColumn colFloor;
        private DevExpress.XtraGrid.Columns.GridColumn colDeviceCount;
        private DevExpress.XtraEditors.GroupControl grpDevices;
        private DevExpress.XtraGrid.GridControl gridDevices;
        private DevExpress.XtraGrid.Views.Grid.GridView viewDevices;
        private DevExpress.XtraGrid.Columns.GridColumn colName;
        private DevExpress.XtraGrid.Columns.GridColumn colType;
        private DevExpress.XtraGrid.Columns.GridColumn colRoom;
        private DevExpress.XtraGrid.Columns.GridColumn colIsOn;
        private DevExpress.XtraGrid.Columns.GridColumn colValue;
        private DevExpress.XtraGrid.Columns.GridColumn colStatus;
        private DevExpress.XtraGrid.Columns.GridColumn colPower;
        private DevExpress.XtraEditors.Repository.RepositoryItemToggleSwitch repoToggle;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repoEmpty;
    }
}
