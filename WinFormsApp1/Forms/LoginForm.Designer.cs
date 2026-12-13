namespace WinFormsApp1.Forms
{
    partial class LoginForm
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
            lblTitle = new DevExpress.XtraEditors.LabelControl();
            lblSubtitle = new DevExpress.XtraEditors.LabelControl();
            lblUsername = new DevExpress.XtraEditors.LabelControl();
            txtUsername = new DevExpress.XtraEditors.TextEdit();
            lblPassword = new DevExpress.XtraEditors.LabelControl();
            txtPassword = new DevExpress.XtraEditors.TextEdit();
            chkShowPassword = new DevExpress.XtraEditors.CheckEdit();
            btnLogin = new DevExpress.XtraEditors.SimpleButton();
            lblError = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)txtUsername.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkShowPassword.Properties).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Appearance.Options.UseFont = true;
            lblTitle.Appearance.Options.UseTextOptions = true;
            lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTitle.Location = new Point(32, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(336, 40);
            lblTitle.Text = "Akıllı Ev";
            //
            // lblSubtitle
            //
            lblSubtitle.Appearance.Options.UseTextOptions = true;
            lblSubtitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblSubtitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblSubtitle.Location = new Point(32, 66);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(336, 20);
            lblSubtitle.Text = "Devam etmek için giriş yapın";
            //
            // lblUsername
            //
            lblUsername.Location = new Point(32, 108);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Kullanıcı adı";
            //
            // txtUsername
            //
            txtUsername.Location = new Point(32, 130);
            txtUsername.Name = "txtUsername";
            txtUsername.Properties.NullValuePrompt = "örn. admin";
            txtUsername.Size = new Size(336, 30);
            txtUsername.TabIndex = 0;
            //
            // lblPassword
            //
            lblPassword.Location = new Point(32, 172);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Şifre";
            //
            // txtPassword
            //
            txtPassword.Location = new Point(32, 194);
            txtPassword.Name = "txtPassword";
            txtPassword.Properties.UseSystemPasswordChar = true;
            txtPassword.Size = new Size(336, 30);
            txtPassword.TabIndex = 1;
            //
            // chkShowPassword
            //
            chkShowPassword.Location = new Point(32, 232);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Properties.Caption = "Şifreyi göster";
            chkShowPassword.Size = new Size(160, 24);
            chkShowPassword.TabIndex = 2;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            //
            // btnLogin
            //
            btnLogin.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Appearance.Options.UseFont = true;
            btnLogin.Location = new Point(32, 270);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(336, 40);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Giriş Yap";
            btnLogin.Click += btnLogin_Click;
            //
            // lblError
            //
            lblError.Appearance.ForeColor = Color.Firebrick;
            lblError.Appearance.Options.UseForeColor = true;
            lblError.Appearance.Options.UseTextOptions = true;
            lblError.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblError.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblError.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblError.Location = new Point(32, 320);
            lblError.Name = "lblError";
            lblError.Size = new Size(336, 40);
            //
            // LoginForm
            //
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 376);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(chkShowPassword);
            Controls.Add(btnLogin);
            Controls.Add(lblError);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Akıllı Ev - Giriş";
            ((System.ComponentModel.ISupportInitialize)txtUsername.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPassword.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkShowPassword.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTitle;
        private DevExpress.XtraEditors.LabelControl lblSubtitle;
        private DevExpress.XtraEditors.LabelControl lblUsername;
        private DevExpress.XtraEditors.TextEdit txtUsername;
        private DevExpress.XtraEditors.LabelControl lblPassword;
        private DevExpress.XtraEditors.TextEdit txtPassword;
        private DevExpress.XtraEditors.CheckEdit chkShowPassword;
        private DevExpress.XtraEditors.SimpleButton btnLogin;
        private DevExpress.XtraEditors.LabelControl lblError;
    }
}
