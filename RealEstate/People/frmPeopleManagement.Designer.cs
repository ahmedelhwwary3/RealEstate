namespace RealEstate.People
{
    partial class frmPeopleManagement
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
            btnRefresh = new Button();
            btnAddNewPerson = new Button();
            label2 = new Label();
            dgvPeople = new DataGridView();
            cmsModify = new ContextMenuStrip(components);
            AddToolStripMenuItem = new ToolStripMenuItem();
            detailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            EditToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            changeStatusToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            cbPersonType = new ComboBox();
            cbStatus = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            btnExportExcel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPeople).BeginInit();
            cmsModify.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1018, 261);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(78, 74);
            btnRefresh.TabIndex = 36;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAddNewPerson
            // 
            btnAddNewPerson.Image = Properties.Resources.addCustomer64;
            btnAddNewPerson.Location = new Point(1112, 260);
            btnAddNewPerson.Name = "btnAddNewPerson";
            btnAddNewPerson.Size = new Size(78, 75);
            btnAddNewPerson.TabIndex = 35;
            btnAddNewPerson.UseVisualStyleBackColor = true;
            btnAddNewPerson.Click += btnAddNewCustomer_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(499, 240);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(207, 39);
            label2.TabIndex = 34;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة الأشخاص";
            // 
            // dgvPeople
            // 
            dgvPeople.AllowUserToAddRows = false;
            dgvPeople.AllowUserToDeleteRows = false;
            dgvPeople.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeople.ContextMenuStrip = cmsModify;
            dgvPeople.Location = new Point(12, 341);
            dgvPeople.Margin = new Padding(4, 3, 4, 3);
            dgvPeople.Name = "dgvPeople";
            dgvPeople.ReadOnly = true;
            dgvPeople.Size = new Size(1178, 439);
            dgvPeople.TabIndex = 33;
            dgvPeople.CellFormatting += dgvPeople_CellFormatting;
            dgvPeople.DataBindingComplete += dgvPeople_DataBindingComplete;
            // 
            // cmsModify
            // 
            cmsModify.Items.AddRange(new ToolStripItem[] { AddToolStripMenuItem, detailsToolStripMenuItem, toolStripMenuItem3, EditToolStripMenuItem, toolStripMenuItem2, changeStatusToolStripMenuItem, deleteToolStripMenuItem });
            cmsModify.Name = "cmsModifyUser";
            cmsModify.Size = new Size(211, 206);
            cmsModify.Opening += cmsModifyUser_Opening;
            // 
            // AddToolStripMenuItem
            // 
            AddToolStripMenuItem.Image = Properties.Resources.Add_New_User_321;
            AddToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            AddToolStripMenuItem.Name = "AddToolStripMenuItem";
            AddToolStripMenuItem.Size = new Size(210, 38);
            AddToolStripMenuItem.Text = "انشاء شخص جديد";
            AddToolStripMenuItem.Click += AddToolStripMenuItem_Click;
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Image = Properties.Resources.details32;
            detailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(210, 38);
            detailsToolStripMenuItem.Text = "تفاصيل الشخص";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(207, 6);
            // 
            // EditToolStripMenuItem
            // 
            EditToolStripMenuItem.Image = Properties.Resources.edit_32;
            EditToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            EditToolStripMenuItem.Name = "EditToolStripMenuItem";
            EditToolStripMenuItem.Size = new Size(210, 38);
            EditToolStripMenuItem.Text = "تعديل الشخص";
            EditToolStripMenuItem.Click += EditToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(207, 6);
            // 
            // changeStatusToolStripMenuItem
            // 
            changeStatusToolStripMenuItem.Image = Properties.Resources.deactivate;
            changeStatusToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            changeStatusToolStripMenuItem.Name = "changeStatusToolStripMenuItem";
            changeStatusToolStripMenuItem.Size = new Size(210, 38);
            changeStatusToolStripMenuItem.Text = "تعطيل الشخص";
            changeStatusToolStripMenuItem.Click += changeStatusToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Image = Properties.Resources.delete;
            deleteToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(210, 38);
            deleteToolStripMenuItem.Text = "حذف الشخص من النظام";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1002, 792);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 32;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(150, 811);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 31;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(58, 811);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 30;
            label3.Text = "الإجمالي";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(587, 313);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 29;
            label1.Text = "بحث";
            // 
            // cbPersonType
            // 
            cbPersonType.FormattingEnabled = true;
            cbPersonType.Items.AddRange(new object[] { "None", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbPersonType.Location = new Point(85, 312);
            cbPersonType.Margin = new Padding(4, 3, 4, 3);
            cbPersonType.Name = "cbPersonType";
            cbPersonType.Size = new Size(195, 23);
            cbPersonType.TabIndex = 28;
            cbPersonType.SelectedIndexChanged += cbPersonType_SelectedIndexChanged;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbStatus.Location = new Point(339, 312);
            cbStatus.Margin = new Padding(4, 3, 4, 3);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(195, 23);
            cbStatus.TabIndex = 27;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(630, 312);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "الاسم أو رقم الهاتف أو الرقم القومي";
            txtFilterValue.Size = new Size(262, 23);
            txtFilterValue.TabIndex = 26;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.people;
            pictureBox1.Location = new Point(468, 11);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pbAction";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(924, 260);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(78, 74);
            btnExportExcel.TabIndex = 169;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // frmPeopleManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 852);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(btnAddNewPerson);
            Controls.Add(label2);
            Controls.Add(dgvPeople);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cbPersonType);
            Controls.Add(cbStatus);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmPeopleManagement";
            Text = "frmPeopleManagement";
            Load += frmPeopleManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPeople).EndInit();
            cmsModify.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRefresh;
        private Button btnAddNewPerson;
        private Label label2;
        private DataGridView dgvPeople;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private Label label1;
        private ComboBox cbPersonType;
        private ComboBox cbStatus;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private ContextMenuStrip cmsModify;
        private ToolStripMenuItem AddToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem3;
        private ToolStripMenuItem EditToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem changeStatusToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private Button btnExportExcel;
    }
}