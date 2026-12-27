namespace RealEstate.Core
{
    partial class frmAddEditSettings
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
            errorProvider1 = new ErrorProvider(components);
            lblTitle = new Label();
            pictureBox5 = new PictureBox();
            btnClose = new Button();
            btnSave = new Button();
            groupBox1 = new GroupBox();
            tblAutoLockSettings = new TableLayoutPanel();
            groupBox3 = new GroupBox();
            label6 = new Label();
            nudEmployeeAutoLock = new NumericUpDown();
            chkEmployeeAutoLock = new CheckBox();
            groupBox2 = new GroupBox();
            label2 = new Label();
            chkAdminAutoLock = new CheckBox();
            nudAdminAutoLock = new NumericUpDown();
            tblFullSettings = new TableLayoutPanel();
            groupBox4 = new GroupBox();
            cbBackupTime = new ComboBox();
            label1 = new Label();
            llSetImage = new LinkLabel();
            llRemoveImage = new LinkLabel();
            pbLogo = new PictureBox();
            txtMainPhone = new TextBox();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            txtAddress = new TextBox();
            txtSecondaryPhone = new TextBox();
            label5 = new Label();
            label4 = new Label();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            txtCompanyName = new TextBox();
            label7 = new Label();
            pictureBox2 = new PictureBox();
            groupBox5 = new GroupBox();
            errorProvider2 = new ErrorProvider(components);
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            groupBox1.SuspendLayout();
            tblAutoLockSettings.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEmployeeAutoLock).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdminAutoLock).BeginInit();
            tblFullSettings.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).BeginInit();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(322, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(186, 37);
            lblTitle.TabIndex = 95;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إعدادات النظام";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.settings;
            pictureBox5.Location = new Point(283, 52);
            pictureBox5.Margin = new Padding(4, 3, 4, 3);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(265, 226);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 99;
            pictureBox5.TabStop = false;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(420, 937);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 8;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(601, 937);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 7;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // groupBox1
            // 
            tblFullSettings.SetColumnSpan(groupBox1, 2);
            groupBox1.Controls.Add(tblAutoLockSettings);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.RightToLeft = RightToLeft.Yes;
            groupBox1.Size = new Size(803, 192);
            groupBox1.TabIndex = 102;
            groupBox1.TabStop = false;
            groupBox1.Text = "الغلق التلقائي";
            // 
            // tblAutoLockSettings
            // 
            tblAutoLockSettings.ColumnCount = 2;
            tblAutoLockSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblAutoLockSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblAutoLockSettings.Controls.Add(groupBox3, 1, 0);
            tblAutoLockSettings.Controls.Add(groupBox2, 0, 0);
            tblAutoLockSettings.Dock = DockStyle.Fill;
            tblAutoLockSettings.Location = new Point(3, 19);
            tblAutoLockSettings.Name = "tblAutoLockSettings";
            tblAutoLockSettings.RowCount = 1;
            tblAutoLockSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblAutoLockSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblAutoLockSettings.Size = new Size(797, 170);
            tblAutoLockSettings.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(nudEmployeeAutoLock);
            groupBox3.Controls.Add(chkEmployeeAutoLock);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(3, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(393, 164);
            groupBox3.TabIndex = 105;
            groupBox3.TabStop = false;
            groupBox3.Text = "الموظف";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(275, 86);
            label6.Name = "label6";
            label6.Size = new Size(98, 15);
            label6.TabIndex = 105;
            label6.Text = "مدة الغلق بالدقائق";
            // 
            // nudEmployeeAutoLock
            // 
            nudEmployeeAutoLock.Location = new Point(149, 84);
            nudEmployeeAutoLock.Name = "nudEmployeeAutoLock";
            nudEmployeeAutoLock.Size = new Size(104, 23);
            nudEmployeeAutoLock.TabIndex = 104;
            // 
            // chkEmployeeAutoLock
            // 
            chkEmployeeAutoLock.AutoSize = true;
            chkEmployeeAutoLock.Location = new Point(225, 41);
            chkEmployeeAutoLock.Name = "chkEmployeeAutoLock";
            chkEmployeeAutoLock.Size = new Size(126, 19);
            chkEmployeeAutoLock.TabIndex = 5;
            chkEmployeeAutoLock.Text = "تفعيل الغلق التلقائي";
            chkEmployeeAutoLock.UseVisualStyleBackColor = true;
            chkEmployeeAutoLock.CheckedChanged += chkEmployeeAutoLock_CheckedChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(chkAdminAutoLock);
            groupBox2.Controls.Add(nudAdminAutoLock);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(402, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(392, 164);
            groupBox2.TabIndex = 104;
            groupBox2.TabStop = false;
            groupBox2.Text = "المدير";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(272, 84);
            label2.Name = "label2";
            label2.Size = new Size(98, 15);
            label2.TabIndex = 2;
            label2.Text = "مدة الغلق بالدقائق";
            // 
            // chkAdminAutoLock
            // 
            chkAdminAutoLock.AutoSize = true;
            chkAdminAutoLock.Location = new Point(231, 41);
            chkAdminAutoLock.Name = "chkAdminAutoLock";
            chkAdminAutoLock.Size = new Size(126, 19);
            chkAdminAutoLock.TabIndex = 4;
            chkAdminAutoLock.Text = "تفعيل الغلق التلقائي";
            chkAdminAutoLock.UseVisualStyleBackColor = true;
            chkAdminAutoLock.CheckedChanged += chkAdminAutoLock_CheckedChanged;
            // 
            // nudAdminAutoLock
            // 
            nudAdminAutoLock.Location = new Point(155, 82);
            nudAdminAutoLock.Name = "nudAdminAutoLock";
            nudAdminAutoLock.Size = new Size(104, 23);
            nudAdminAutoLock.TabIndex = 1;
            // 
            // tblFullSettings
            // 
            tblFullSettings.BackColor = Color.Silver;
            tblFullSettings.ColumnCount = 2;
            tblFullSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFullSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFullSettings.Controls.Add(groupBox1, 0, 0);
            tblFullSettings.Controls.Add(groupBox4, 0, 1);
            tblFullSettings.Location = new Point(11, 620);
            tblFullSettings.Name = "tblFullSettings";
            tblFullSettings.RowCount = 2;
            tblFullSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 65.4867249F));
            tblFullSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 34.5132751F));
            tblFullSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblFullSettings.Size = new Size(809, 303);
            tblFullSettings.TabIndex = 103;
            // 
            // groupBox4
            // 
            tblFullSettings.SetColumnSpan(groupBox4, 2);
            groupBox4.Controls.Add(cbBackupTime);
            groupBox4.Controls.Add(label1);
            groupBox4.Dock = DockStyle.Fill;
            groupBox4.Location = new Point(3, 201);
            groupBox4.Name = "groupBox4";
            groupBox4.RightToLeft = RightToLeft.Yes;
            groupBox4.Size = new Size(803, 99);
            groupBox4.TabIndex = 103;
            groupBox4.TabStop = false;
            groupBox4.Text = "النسخ التلقائي";
            // 
            // cbBackupTime
            // 
            cbBackupTime.FormattingEnabled = true;
            cbBackupTime.Location = new Point(418, 40);
            cbBackupTime.Name = "cbBackupTime";
            cbBackupTime.Size = new Size(267, 23);
            cbBackupTime.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(716, 43);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 3;
            label1.Text = "توقيت النسخ";
            // 
            // llSetImage
            // 
            llSetImage.AutoSize = true;
            llSetImage.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llSetImage.Location = new Point(636, 261);
            llSetImage.Margin = new Padding(4, 0, 4, 0);
            llSetImage.Name = "llSetImage";
            llSetImage.Size = new Size(63, 15);
            llSetImage.TabIndex = 117;
            llSetImage.TabStop = true;
            llSetImage.Text = "وضع صورة";
            llSetImage.LinkClicked += llSetImage_LinkClicked;
            // 
            // llRemoveImage
            // 
            llRemoveImage.AutoSize = true;
            llRemoveImage.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llRemoveImage.Location = new Point(635, 286);
            llRemoveImage.Margin = new Padding(4, 0, 4, 0);
            llRemoveImage.Name = "llRemoveImage";
            llRemoveImage.Size = new Size(65, 15);
            llRemoveImage.TabIndex = 118;
            llRemoveImage.TabStop = true;
            llRemoveImage.Text = "إزالة الصورة";
            llRemoveImage.LinkClicked += llRemoveImage_LinkClicked;
            // 
            // pbLogo
            // 
            pbLogo.Image = Properties.Resources.logo_placeholer;
            pbLogo.Location = new Point(545, 33);
            pbLogo.Margin = new Padding(4, 3, 4, 3);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(233, 212);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 116;
            pbLogo.TabStop = false;
            // 
            // txtMainPhone
            // 
            txtMainPhone.Location = new Point(233, 122);
            txtMainPhone.Margin = new Padding(4, 3, 4, 3);
            txtMainPhone.Name = "txtMainPhone";
            txtMainPhone.Size = new Size(280, 23);
            txtMainPhone.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(75, 122);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(74, 20);
            label3.TabIndex = 114;
            label3.Text = "رقم الهاتف";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.phone;
            pictureBox1.Location = new Point(178, 117);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(32, 32);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 115;
            pictureBox1.TabStop = false;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(233, 238);
            txtAddress.Margin = new Padding(4, 3, 4, 3);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(280, 23);
            txtAddress.TabIndex = 3;
            // 
            // txtSecondaryPhone
            // 
            txtSecondaryPhone.Location = new Point(232, 180);
            txtSecondaryPhone.Margin = new Padding(4, 3, 4, 3);
            txtSecondaryPhone.Name = "txtSecondaryPhone";
            txtSecondaryPhone.Size = new Size(280, 23);
            txtSecondaryPhone.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(97, 238);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(52, 20);
            label5.TabIndex = 110;
            label5.Text = "العنوان";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(38, 180);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(111, 20);
            label4.TabIndex = 109;
            label4.Text = "رقم هاتف إضافي";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.address;
            pictureBox4.Location = new Point(177, 229);
            pictureBox4.Margin = new Padding(4, 3, 4, 3);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(32, 32);
            pictureBox4.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox4.TabIndex = 112;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.phone2;
            pictureBox3.Location = new Point(177, 173);
            pictureBox3.Margin = new Padding(4, 3, 4, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(32, 32);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 111;
            pictureBox3.TabStop = false;
            // 
            // txtCompanyName
            // 
            txtCompanyName.Location = new Point(233, 64);
            txtCompanyName.Margin = new Padding(4, 3, 4, 3);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(280, 23);
            txtCompanyName.TabIndex = 0;
            txtCompanyName.Validating += txtCompanyName_Validating;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(13, 64);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(136, 20);
            label7.TabIndex = 105;
            label7.Text = "اسم الشركة / المقاول";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Id;
            pictureBox2.Location = new Point(178, 61);
            pictureBox2.Margin = new Padding(4, 3, 4, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 106;
            pictureBox2.TabStop = false;
            // 
            // groupBox5
            // 
            groupBox5.BackColor = Color.WhiteSmoke;
            groupBox5.Controls.Add(pbLogo);
            groupBox5.Controls.Add(llSetImage);
            groupBox5.Controls.Add(pictureBox2);
            groupBox5.Controls.Add(llRemoveImage);
            groupBox5.Controls.Add(label7);
            groupBox5.Controls.Add(txtCompanyName);
            groupBox5.Controls.Add(txtMainPhone);
            groupBox5.Controls.Add(pictureBox3);
            groupBox5.Controls.Add(label3);
            groupBox5.Controls.Add(pictureBox4);
            groupBox5.Controls.Add(pictureBox1);
            groupBox5.Controls.Add(label4);
            groupBox5.Controls.Add(txtAddress);
            groupBox5.Controls.Add(label5);
            groupBox5.Controls.Add(txtSecondaryPhone);
            groupBox5.Location = new Point(11, 289);
            groupBox5.Name = "groupBox5";
            groupBox5.RightToLeft = RightToLeft.Yes;
            groupBox5.Size = new Size(809, 314);
            groupBox5.TabIndex = 119;
            groupBox5.TabStop = false;
            groupBox5.Text = "بيانات الشركة";
            // 
            // errorProvider2
            // 
            errorProvider2.ContainerControl = this;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmAddEditSettings
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(832, 1004);
            Controls.Add(groupBox5);
            Controls.Add(btnSave);
            Controls.Add(tblFullSettings);
            Controls.Add(btnClose);
            Controls.Add(pictureBox5);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "frmAddEditSettings";
            Text = "frmAddEditSystemSettings";
            Load += frmSettings_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            groupBox1.ResumeLayout(false);
            tblAutoLockSettings.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEmployeeAutoLock).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdminAutoLock).EndInit();
            tblFullSettings.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ErrorProvider errorProvider1;
        private Label lblTitle;
        private PictureBox pictureBox5;
        private Button btnClose;
        private Button btnSave;
        private GroupBox groupBox1;
        private TableLayoutPanel tblFullSettings;
        private Label label2;
        private NumericUpDown nudAdminAutoLock;
        private CheckBox chkAdminAutoLock;
        private TableLayoutPanel tblAutoLockSettings;
        private GroupBox groupBox3;
        private Label label6;
        private NumericUpDown nudEmployeeAutoLock;
        private CheckBox chkEmployeeAutoLock;
        private GroupBox groupBox2;
        private GroupBox groupBox4;
        private ComboBox cbBackupTime;
        private Label label1;
        private LinkLabel llSetImage;
        private LinkLabel llRemoveImage;
        private PictureBox pbLogo;
        private TextBox txtMainPhone;
        private Label label3;
        private PictureBox pictureBox1;
        private TextBox txtAddress;
        private TextBox txtSecondaryPhone;
        private Label label5;
        private Label label4;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private TextBox txtCompanyName;
        private Label label7;
        private PictureBox pictureBox2;
        private GroupBox groupBox5;
        private ErrorProvider errorProvider2;
        private OpenFileDialog openFileDialog1;
    }
}