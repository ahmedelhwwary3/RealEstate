namespace RealEstate.Settings
{
    partial class frmAddEditSystemSettings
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
            chkEmploteeAutoLock = new CheckBox();
            groupBox2 = new GroupBox();
            label2 = new Label();
            chkAdminAutoLock = new CheckBox();
            nudAdminAutoLock = new NumericUpDown();
            tblFullSettings = new TableLayoutPanel();
            groupBox4 = new GroupBox();
            cbBackupTime = new ComboBox();
            label1 = new Label();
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
            lblTitle.Location = new Point(208, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(186, 37);
            lblTitle.TabIndex = 95;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إعدادات النظام";
            // 
            // pictureBox5
            // 
            pictureBox5.Anchor = AnchorStyles.None;
            pictureBox5.Image = Properties.Resources.settings;
            pictureBox5.Location = new Point(169, 58);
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
            btnClose.Location = new Point(172, 554);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 101;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(353, 554);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 100;
            btnSave.Text = " ";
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
            groupBox1.Size = new Size(504, 142);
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
            tblAutoLockSettings.Size = new Size(498, 120);
            tblAutoLockSettings.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(nudEmployeeAutoLock);
            groupBox3.Controls.Add(chkEmploteeAutoLock);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(3, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(243, 114);
            groupBox3.TabIndex = 105;
            groupBox3.TabStop = false;
            groupBox3.Text = "الموظف";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(136, 74);
            label6.Name = "label6";
            label6.Size = new Size(98, 15);
            label6.TabIndex = 105;
            label6.Text = "مدة الغلق بالدقائق";
            // 
            // nudEmployeeAutoLock
            // 
            nudEmployeeAutoLock.Location = new Point(19, 72);
            nudEmployeeAutoLock.Name = "nudEmployeeAutoLock";
            nudEmployeeAutoLock.Size = new Size(104, 23);
            nudEmployeeAutoLock.TabIndex = 104;
            // 
            // chkEmploteeAutoLock
            // 
            chkEmploteeAutoLock.AutoSize = true;
            chkEmploteeAutoLock.Location = new Point(95, 29);
            chkEmploteeAutoLock.Name = "chkEmploteeAutoLock";
            chkEmploteeAutoLock.Size = new Size(126, 19);
            chkEmploteeAutoLock.TabIndex = 0;
            chkEmploteeAutoLock.Text = "تفعيل الغلق التلقائي";
            chkEmploteeAutoLock.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(chkAdminAutoLock);
            groupBox2.Controls.Add(nudAdminAutoLock);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(252, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(243, 114);
            groupBox2.TabIndex = 104;
            groupBox2.TabStop = false;
            groupBox2.Text = "المدير";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(136, 72);
            label2.Name = "label2";
            label2.Size = new Size(98, 15);
            label2.TabIndex = 2;
            label2.Text = "مدة الغلق بالدقائق";
            // 
            // chkAdminAutoLock
            // 
            chkAdminAutoLock.AutoSize = true;
            chkAdminAutoLock.Location = new Point(95, 29);
            chkAdminAutoLock.Name = "chkAdminAutoLock";
            chkAdminAutoLock.Size = new Size(126, 19);
            chkAdminAutoLock.TabIndex = 0;
            chkAdminAutoLock.Text = "تفعيل الغلق التلقائي";
            chkAdminAutoLock.UseVisualStyleBackColor = true;
            // 
            // nudAdminAutoLock
            // 
            nudAdminAutoLock.Location = new Point(19, 70);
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
            tblFullSettings.Location = new Point(47, 307);
            tblFullSettings.Name = "tblFullSettings";
            tblFullSettings.RowCount = 2;
            tblFullSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 65.4867249F));
            tblFullSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 34.5132751F));
            tblFullSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tblFullSettings.Size = new Size(510, 226);
            tblFullSettings.TabIndex = 103;
            // 
            // groupBox4
            // 
            tblFullSettings.SetColumnSpan(groupBox4, 2);
            groupBox4.Controls.Add(cbBackupTime);
            groupBox4.Controls.Add(label1);
            groupBox4.Dock = DockStyle.Fill;
            groupBox4.Location = new Point(3, 151);
            groupBox4.Name = "groupBox4";
            groupBox4.RightToLeft = RightToLeft.Yes;
            groupBox4.Size = new Size(504, 72);
            groupBox4.TabIndex = 103;
            groupBox4.TabStop = false;
            groupBox4.Text = "النسخ التلقائي";
            // 
            // cbBackupTime
            // 
            cbBackupTime.FormattingEnabled = true;
            cbBackupTime.Location = new Point(122, 30);
            cbBackupTime.Name = "cbBackupTime";
            cbBackupTime.Size = new Size(267, 23);
            cbBackupTime.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(420, 33);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 3;
            label1.Text = "توقيت النسخ";
            // 
            // frmSystemSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(597, 615);
            Controls.Add(btnSave);
            Controls.Add(tblFullSettings);
            Controls.Add(btnClose);
            Controls.Add(pictureBox5);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "frmAddEditSystemSettings";
            Text = "frmAddEditSystemSettings";
            Load += frmSystemSettings_Load;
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
        private CheckBox chkEmploteeAutoLock;
        private GroupBox groupBox2;
        private GroupBox groupBox4;
        private ComboBox cbBackupTime;
        private Label label1;
    }
}