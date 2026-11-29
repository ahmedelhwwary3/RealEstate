namespace RealEstate.Buildings
{
    partial class frmApartmentsManagement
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
            lblCount = new Label();
            label7 = new Label();
            btnClose = new Button();
            panel41 = new Panel();
            dgvApartments = new DataGridView();
            btnExportExcel = new Button();
            btnAddApartment = new Button();
            btnRefresh = new Button();
            cbBlockStatus = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            cbApartmentConstructionStatus = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            cbBuildings = new ComboBox();
            cmsApartments = new ContextMenuStrip(components);
            addApartmentToolStripMenuItem = new ToolStripMenuItem();
            editApartmentToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            changeApartmentStatusToolStripMenuItem = new ToolStripMenuItem();
            deleteApartmentToolStripMenuItem = new ToolStripMenuItem();
            detailsToolStripMenuItem = new ToolStripMenuItem();
            cbIsActive = new ComboBox();
            cbFinishingTypes = new ComboBox();
            panel41.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApartments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            cmsApartments.SuspendLayout();
            SuspendLayout();
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(168, 833);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 188;
            lblCount.Text = "???";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(76, 833);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(58, 20);
            label7.TabIndex = 187;
            label7.Text = "الإجمالي";
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(1000, 817);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(133, 54);
            btnClose.TabIndex = 186;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // panel41
            // 
            panel41.BorderStyle = BorderStyle.FixedSingle;
            panel41.Controls.Add(dgvApartments);
            panel41.Location = new Point(8, 368);
            panel41.Name = "panel41";
            panel41.Size = new Size(1180, 441);
            panel41.TabIndex = 185;
            // 
            // dgvApartments
            // 
            dgvApartments.AllowUserToAddRows = false;
            dgvApartments.AllowUserToDeleteRows = false;
            dgvApartments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApartments.Dock = DockStyle.Fill;
            dgvApartments.Location = new Point(0, 0);
            dgvApartments.Margin = new Padding(4, 3, 4, 3);
            dgvApartments.Name = "dgvApartments";
            dgvApartments.ReadOnly = true;
            dgvApartments.Size = new Size(1178, 439);
            dgvApartments.TabIndex = 138;
            dgvApartments.CellFormatting += dgvApartments_CellFormatting;
            dgvApartments.DataBindingComplete += dgvApartments_DataBindingComplete;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(927, 297);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 184;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnAddApartment
            // 
            btnAddApartment.AllowDrop = true;
            btnAddApartment.Image = Properties.Resources.add_new;
            btnAddApartment.Location = new Point(1022, 297);
            btnAddApartment.Name = "btnAddApartment";
            btnAddApartment.Size = new Size(71, 64);
            btnAddApartment.TabIndex = 183;
            btnAddApartment.UseVisualStyleBackColor = true;
            btnAddApartment.Click += btnAddApartment_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1117, 297);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 182;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // cbBlockStatus
            // 
            cbBlockStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBlockStatus.FormattingEnabled = true;
            cbBlockStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbBlockStatus.Location = new Point(65, 338);
            cbBlockStatus.Margin = new Padding(4, 3, 4, 3);
            cbBlockStatus.Name = "cbBlockStatus";
            cbBlockStatus.Size = new Size(226, 23);
            cbBlockStatus.TabIndex = 181;
            cbBlockStatus.SelectedIndexChanged += cbBlockStatus_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(535, 241);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(160, 39);
            label2.TabIndex = 180;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة الشقق";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(601, 300);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 179;
            label1.Text = "بحث";
            // 
            // cbApartmentConstructionStatus
            // 
            cbApartmentConstructionStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbApartmentConstructionStatus.FormattingEnabled = true;
            cbApartmentConstructionStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbApartmentConstructionStatus.Location = new Point(353, 297);
            cbApartmentConstructionStatus.Margin = new Padding(4, 3, 4, 3);
            cbApartmentConstructionStatus.Name = "cbApartmentConstructionStatus";
            cbApartmentConstructionStatus.Size = new Size(226, 23);
            cbApartmentConstructionStatus.TabIndex = 178;
            cbApartmentConstructionStatus.SelectedIndexChanged += cbApartmentConstructionStatus_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(644, 297);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "اسم المبني أو رقم الشقة أو رقم الدور";
            txtFilterValue.Size = new Size(226, 23);
            txtFilterValue.TabIndex = 177;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.apartmen256t;
            pictureBox1.Location = new Point(489, 7);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 176;
            pictureBox1.TabStop = false;
            // 
            // cbBuildings
            // 
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbBuildings.Location = new Point(644, 340);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(226, 23);
            cbBuildings.TabIndex = 189;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // cmsApartments
            // 
            cmsApartments.Items.AddRange(new ToolStripItem[] { detailsToolStripMenuItem, addApartmentToolStripMenuItem, editApartmentToolStripMenuItem, toolStripMenuItem1, changeApartmentStatusToolStripMenuItem, deleteApartmentToolStripMenuItem });
            cmsApartments.Name = "cmsApartments";
            cmsApartments.Size = new Size(197, 222);
            cmsApartments.Opening += cmsApartments_Opening;
            // 
            // addApartmentToolStripMenuItem
            // 
            addApartmentToolStripMenuItem.Image = Properties.Resources.add32_;
            addApartmentToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addApartmentToolStripMenuItem.Name = "addApartmentToolStripMenuItem";
            addApartmentToolStripMenuItem.Size = new Size(196, 38);
            addApartmentToolStripMenuItem.Text = "إضافة شقة";
            addApartmentToolStripMenuItem.Click += addApartmentToolStripMenuItem_Click;
            // 
            // editApartmentToolStripMenuItem
            // 
            editApartmentToolStripMenuItem.Image = Properties.Resources.edit_32;
            editApartmentToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            editApartmentToolStripMenuItem.Name = "editApartmentToolStripMenuItem";
            editApartmentToolStripMenuItem.Size = new Size(196, 38);
            editApartmentToolStripMenuItem.Text = "تعديل الشقة";
            editApartmentToolStripMenuItem.Click += editApartmentToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(193, 6);
            // 
            // changeApartmentStatusToolStripMenuItem
            // 
            changeApartmentStatusToolStripMenuItem.Image = Properties.Resources.deactivate;
            changeApartmentStatusToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            changeApartmentStatusToolStripMenuItem.Name = "changeApartmentStatusToolStripMenuItem";
            changeApartmentStatusToolStripMenuItem.Size = new Size(196, 38);
            changeApartmentStatusToolStripMenuItem.Text = "تعطيل الشقة";
            changeApartmentStatusToolStripMenuItem.Click += changeApartmentStatusToolStripMenuItem_Click;
            // 
            // deleteApartmentToolStripMenuItem
            // 
            deleteApartmentToolStripMenuItem.Image = Properties.Resources.delete;
            deleteApartmentToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteApartmentToolStripMenuItem.Name = "deleteApartmentToolStripMenuItem";
            deleteApartmentToolStripMenuItem.Size = new Size(196, 38);
            deleteApartmentToolStripMenuItem.Text = "حذف الشقة";
            deleteApartmentToolStripMenuItem.Click += deleteApartmentToolStripMenuItem_Click;
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Image = Properties.Resources.details32;
            detailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(196, 38);
            detailsToolStripMenuItem.Text = "تفاصيل الشقة";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // cbIsActive
            // 
            cbIsActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cbIsActive.FormattingEnabled = true;
            cbIsActive.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbIsActive.Location = new Point(353, 340);
            cbIsActive.Margin = new Padding(4, 3, 4, 3);
            cbIsActive.Name = "cbIsActive";
            cbIsActive.Size = new Size(226, 23);
            cbIsActive.TabIndex = 190;
            cbIsActive.SelectedIndexChanged += cbIsActive_SelectedIndexChanged;
            // 
            // cbFinishingTypes
            // 
            cbFinishingTypes.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFinishingTypes.FormattingEnabled = true;
            cbFinishingTypes.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbFinishingTypes.Location = new Point(65, 297);
            cbFinishingTypes.Margin = new Padding(4, 3, 4, 3);
            cbFinishingTypes.Name = "cbFinishingTypes";
            cbFinishingTypes.Size = new Size(226, 23);
            cbFinishingTypes.TabIndex = 191;
            cbFinishingTypes.SelectedIndexChanged += cbFinishingTypes_SelectedIndexChanged;
            // 
            // frmApartmentsManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 880);
            ContextMenuStrip = cmsApartments;
            Controls.Add(cbFinishingTypes);
            Controls.Add(cbIsActive);
            Controls.Add(cbBuildings);
            Controls.Add(lblCount);
            Controls.Add(label7);
            Controls.Add(btnClose);
            Controls.Add(panel41);
            Controls.Add(btnExportExcel);
            Controls.Add(btnAddApartment);
            Controls.Add(btnRefresh);
            Controls.Add(cbBlockStatus);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbApartmentConstructionStatus);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmApartmentsManagement";
            Text = "frmApartmentsManagement";
            Load += frmApartmentsManagement_Load;
            panel41.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvApartments).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            cmsApartments.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCount;
        private Label label7;
        private Button btnClose;
        private Panel panel41;
        private DataGridView dgvApartments;
        private Button btnExportExcel;
        private Button btnAddApartment;
        private Button btnRefresh;
        private ComboBox cbBlockStatus;
        private Label label2;
        private Label label1;
        private ComboBox cbApartmentConstructionStatus;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private ComboBox cbBuildings;
        private ContextMenuStrip cmsApartments;
        private ToolStripMenuItem addApartmentToolStripMenuItem;
        private ToolStripMenuItem editApartmentToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem changeApartmentStatusToolStripMenuItem;
        private ToolStripMenuItem deleteApartmentToolStripMenuItem;
        private ComboBox cbIsActive;
        private ComboBox cbFinishingTypes;
        private ToolStripMenuItem detailsToolStripMenuItem;
    }
}