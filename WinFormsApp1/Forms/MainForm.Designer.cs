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
            pnlTop = new Panel();
            lblWelcome = new Label();
            btnLogout = new Button();
            splitMain = new SplitContainer();
            lblRooms = new Label();
            lstRooms = new ListBox();
            lvDevices = new ListView();
            colName = new ColumnHeader();
            colType = new ColumnHeader();
            colState = new ColumnHeader();
            colValue = new ColumnHeader();
            lblDevices = new Label();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            SuspendLayout();
            //
            // pnlTop
            //
            pnlTop.Controls.Add(lblWelcome);
            pnlTop.Controls.Add(btnLogout);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(12, 8, 12, 8);
            pnlTop.Size = new Size(900, 52);
            //
            // lblWelcome
            //
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnLogout
            //
            btnLogout.Dock = DockStyle.Right;
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 36);
            btnLogout.Text = "Çıkış Yap";
            btnLogout.Click += btnLogout_Click;
            //
            // splitMain
            //
            splitMain.Dock = DockStyle.Fill;
            splitMain.Name = "splitMain";
            splitMain.Panel1.Controls.Add(lstRooms);
            splitMain.Panel1.Controls.Add(lblRooms);
            splitMain.Panel1.Padding = new Padding(12, 0, 0, 12);
            splitMain.Panel2.Controls.Add(lvDevices);
            splitMain.Panel2.Controls.Add(lblDevices);
            splitMain.Panel2.Padding = new Padding(0, 0, 12, 12);
            splitMain.Size = new Size(900, 498);
            splitMain.SplitterDistance = 240;
            //
            // lblRooms
            //
            lblRooms.Dock = DockStyle.Top;
            lblRooms.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRooms.Name = "lblRooms";
            lblRooms.Size = new Size(228, 28);
            lblRooms.Text = "Odalar";
            //
            // lstRooms
            //
            lstRooms.Dock = DockStyle.Fill;
            lstRooms.IntegralHeight = false;
            lstRooms.Name = "lstRooms";
            lstRooms.SelectedIndexChanged += lstRooms_SelectedIndexChanged;
            //
            // lblDevices
            //
            lblDevices.Dock = DockStyle.Top;
            lblDevices.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDevices.Name = "lblDevices";
            lblDevices.Size = new Size(644, 28);
            lblDevices.Text = "Cihazlar";
            //
            // lvDevices
            //
            lvDevices.Columns.AddRange(new ColumnHeader[] { colName, colType, colState, colValue });
            lvDevices.Dock = DockStyle.Fill;
            lvDevices.FullRowSelect = true;
            lvDevices.Name = "lvDevices";
            lvDevices.View = View.Details;
            //
            // columns
            //
            colName.Text = "Cihaz";
            colName.Width = 240;
            colType.Text = "Tür";
            colType.Width = 140;
            colState.Text = "Durum";
            colState.Width = 100;
            colValue.Text = "Tüketim";
            colValue.Width = 100;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 550);
            Controls.Add(splitMain);
            Controls.Add(pnlTop);
            MinimumSize = new Size(700, 400);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Akıllı Ev Otomasyonu";
            Load += MainForm_Load;
            pnlTop.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblWelcome;
        private Button btnLogout;
        private SplitContainer splitMain;
        private Label lblRooms;
        private ListBox lstRooms;
        private ListView lvDevices;
        private ColumnHeader colName;
        private ColumnHeader colType;
        private ColumnHeader colState;
        private ColumnHeader colValue;
        private Label lblDevices;
    }
}
