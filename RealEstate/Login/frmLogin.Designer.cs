namespace PresentationLayer.AddLogin
{
    partial class frmLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            chkRemember = new CheckBox();
            label6 = new Label();
            label5 = new Label();
            txtPassword = new TextBox();
            txtUserName = new TextBox();
            btnAddLogin = new Button();
            btnClose = new Button();
            lblFooter = new Label();
            lblAppName = new Label();
            label1 = new Label();
            errorProvider1 = new ErrorProvider(components);
            chkShowPassword = new CheckBox();
            tblScreen = new TableLayoutPanel();
            pnlLogin = new Panel();
            pnlLogo = new Panel();
            pbLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            tblScreen.SuspendLayout();
            pnlLogin.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Checked = true;
            chkRemember.CheckState = CheckState.Checked;
            chkRemember.Location = new Point(292, 331);
            chkRemember.Margin = new Padding(4, 3, 4, 3);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(60, 19);
            chkRemember.TabIndex = 16;
            chkRemember.Text = "تذكرني";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(78, 285);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 24;
            label6.Text = "كلمة السر";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(59, 240);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 23;
            label5.Text = "اسم المستخدم";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(176, 285);
            txtPassword.Margin = new Padding(4, 3, 4, 3);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(220, 23);
            txtPassword.TabIndex = 1;
            txtPassword.Validating += txtPassword_Validating;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(176, 240);
            txtUserName.Margin = new Padding(4, 3, 4, 3);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(220, 23);
            txtUserName.TabIndex = 0;
            txtUserName.Validating += txtUserName_Validating;
            // 
            // btnAddLogin
            // 
            btnAddLogin.Location = new Point(292, 391);
            btnAddLogin.Margin = new Padding(4, 3, 4, 3);
            btnAddLogin.Name = "btnAddLogin";
            btnAddLogin.Size = new Size(133, 54);
            btnAddLogin.TabIndex = 2;
            btnAddLogin.Text = "تسجيل دخول";
            btnAddLogin.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddLogin.UseVisualStyleBackColor = true;
            btnAddLogin.Click += btnLogin_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = RealEstate.Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(469, 9);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(66, 59);
            btnClose.TabIndex = 22;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Font = new Font("Stencil", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFooter.ForeColor = Color.Black;
            lblFooter.Location = new Point(92, 610);
            lblFooter.Margin = new Padding(4, 0, 4, 0);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(362, 42);
            lblFooter.TabIndex = 21;
            lblFooter.Text = "@ahmed elhwwary";
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.BackColor = Color.Transparent;
            lblAppName.Font = new Font("Stencil", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.Black;
            lblAppName.Location = new Point(151, 555);
            lblAppName.Margin = new Padding(4, 0, 4, 0);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(244, 42);
            lblAppName.TabIndex = 19;
            lblAppName.Text = "نظام إدارة العقارات";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Stencil", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(189, 502);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(168, 42);
            label1.TabIndex = 17;
            label1.Text = "مرحباً بك في";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(174, 331);
            chkShowPassword.Margin = new Padding(4, 3, 4, 3);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(100, 19);
            chkShowPassword.TabIndex = 25;
            chkShowPassword.Text = "اظهر كلمة السر";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // tblScreen
            // 
            tblScreen.ColumnCount = 2;
            tblScreen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.5421257F));
            tblScreen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.4578743F));
            tblScreen.Controls.Add(pnlLogin, 1, 0);
            tblScreen.Controls.Add(pnlLogo, 0, 0);
            tblScreen.Dock = DockStyle.Fill;
            tblScreen.Location = new Point(0, 0);
            tblScreen.Name = "tblScreen";
            tblScreen.RowCount = 1;
            tblScreen.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblScreen.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblScreen.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblScreen.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblScreen.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblScreen.Size = new Size(1092, 678);
            tblScreen.TabIndex = 26;
            // 
            // pnlLogin
            // 
            pnlLogin.Controls.Add(label5);
            pnlLogin.Controls.Add(btnClose);
            pnlLogin.Controls.Add(chkShowPassword);
            pnlLogin.Controls.Add(label1);
            pnlLogin.Controls.Add(chkRemember);
            pnlLogin.Controls.Add(lblAppName);
            pnlLogin.Controls.Add(label6);
            pnlLogin.Controls.Add(lblFooter);
            pnlLogin.Controls.Add(btnAddLogin);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Controls.Add(txtUserName);
            pnlLogin.Dock = DockStyle.Fill;
            pnlLogin.Location = new Point(544, 3);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(545, 672);
            pnlLogin.TabIndex = 0;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(pbLogo);
            pnlLogo.Dock = DockStyle.Fill;
            pnlLogo.Location = new Point(3, 3);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(535, 672);
            pnlLogo.TabIndex = 1;
            // 
            // pbLogo
            // 
            pbLogo.BackgroundImage = RealEstate.Properties.Resources.logo2;
            pbLogo.BackgroundImageLayout = ImageLayout.Stretch;
            pbLogo.Dock = DockStyle.Fill;
            pbLogo.Location = new Point(0, 0);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(535, 672);
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // frmLogin
            // 
            AcceptButton = btnAddLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(1092, 678);
            Controls.Add(tblScreen);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Tag = "MainTitle";
            Text = "frmLogin";
            Load += frmLogin_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            tblScreen.ResumeLayout(false);
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.CheckBox chkRemember;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Button btnAddLogin;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private TableLayoutPanel tblScreen;
        private Panel pnlLogin;
        private Panel pnlLogo;
        private PictureBox pbLogo;
    }
}