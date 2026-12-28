namespace RealEstate.Buildings
{
    partial class frmBuildingsManagement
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
            label2 = new Label();
            cbStatus = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            cbConstructionStatus = new ComboBox();
            btnExportExcel = new Button();
            btnAddExpense = new Button();
            btnRefresh = new Button();
            panel41 = new Panel();
            dgvBuildings = new DataGridView();
            cmsBuildings = new ContextMenuStrip(components);
            detailsToolStripMenuItem = new ToolStripMenuItem();
            addBuildingToolStripMenuItem = new ToolStripMenuItem();
            addApartmentToolStripMenuItem = new ToolStripMenuItem();
            editBuildingToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            changeStatusToolStripMenuItem = new ToolStripMenuItem();
            deleteBuildingToolStripMenuItem = new ToolStripMenuItem();
            lblCount = new Label();
            label7 = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel41.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBuildings).BeginInit();
            cmsBuildings.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(533, 240);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(172, 39);
            label2.TabIndex = 27;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة المباني";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbStatus.Location = new Point(387, 304);
            cbStatus.Margin = new Padding(4, 3, 4, 3);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(226, 23);
            cbStatus.TabIndex = 4;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(648, 304);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "بحث باسم المبني";
            txtFilterValue.Size = new Size(262, 23);
            txtFilterValue.TabIndex = 3;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.building256;
            pictureBox1.Location = new Point(487, 6);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 23;
            pictureBox1.TabStop = false;
            // 
            // cbConstructionStatus
            // 
            cbConstructionStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbConstructionStatus.FormattingEnabled = true;
            cbConstructionStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbConstructionStatus.Location = new Point(104, 304);
            cbConstructionStatus.Margin = new Padding(4, 3, 4, 3);
            cbConstructionStatus.Name = "cbConstructionStatus";
            cbConstructionStatus.Size = new Size(226, 23);
            cbConstructionStatus.TabIndex = 5;
            cbConstructionStatus.SelectedIndexChanged += cbConstructionStatus_SelectedIndexChanged;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(931, 263);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 2;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnAddExpense
            // 
            btnAddExpense.AllowDrop = true;
            btnAddExpense.Image = Properties.Resources.add_new;
            btnAddExpense.Location = new Point(1026, 263);
            btnAddExpense.Name = "btnAddExpense";
            btnAddExpense.Size = new Size(71, 64);
            btnAddExpense.TabIndex = 1;
            btnAddExpense.UseVisualStyleBackColor = true;
            btnAddExpense.Click += btnAddExpense_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1121, 263);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 0;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panel41
            // 
            panel41.BorderStyle = BorderStyle.FixedSingle;
            panel41.Controls.Add(dgvBuildings);
            panel41.Location = new Point(12, 334);
            panel41.Name = "panel41";
            panel41.Size = new Size(1180, 441);
            panel41.TabIndex = 172;
            // 
            // dgvBuildings
            // 
            dgvBuildings.AllowUserToAddRows = false;
            dgvBuildings.AllowUserToDeleteRows = false;
            dgvBuildings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBuildings.ContextMenuStrip = cmsBuildings;
            dgvBuildings.Dock = DockStyle.Fill;
            dgvBuildings.Location = new Point(0, 0);
            dgvBuildings.Margin = new Padding(4, 3, 4, 3);
            dgvBuildings.Name = "dgvBuildings";
            dgvBuildings.ReadOnly = true;
            dgvBuildings.Size = new Size(1178, 439);
            dgvBuildings.TabIndex = 138;
            dgvBuildings.CellFormatting += dgvBuildings_CellFormatting;
            dgvBuildings.DataBindingComplete += dgvReport_DataBindingComplete;
            // 
            // cmsBuildings
            // 
            cmsBuildings.Items.AddRange(new ToolStripItem[] { detailsToolStripMenuItem, addBuildingToolStripMenuItem, addApartmentToolStripMenuItem, editBuildingToolStripMenuItem, toolStripMenuItem1, changeStatusToolStripMenuItem, deleteBuildingToolStripMenuItem });
            cmsBuildings.Name = "cmsBuildings";
            cmsBuildings.Size = new Size(197, 260);
            cmsBuildings.Opening += cmsBuildings_Opening;
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Image = Properties.Resources.details32;
            detailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(196, 38);
            detailsToolStripMenuItem.Text = "تفاصيل المبنى";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // addBuildingToolStripMenuItem
            // 
            addBuildingToolStripMenuItem.Image = Properties.Resources.add32_;
            addBuildingToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addBuildingToolStripMenuItem.Name = "addBuildingToolStripMenuItem";
            addBuildingToolStripMenuItem.Size = new Size(196, 38);
            addBuildingToolStripMenuItem.Text = "إضافة المبنى";
            addBuildingToolStripMenuItem.Click += addBuildingToolStripMenuItem_Click;
            // 
            // addApartmentToolStripMenuItem
            // 
            addApartmentToolStripMenuItem.Image = Properties.Resources.apartment;
            addApartmentToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addApartmentToolStripMenuItem.Name = "addApartmentToolStripMenuItem";
            addApartmentToolStripMenuItem.Size = new Size(196, 38);
            addApartmentToolStripMenuItem.Text = "إضافة شقة";
            addApartmentToolStripMenuItem.Click += addApartmentToolStripMenuItem_Click;
            // 
            // editBuildingToolStripMenuItem
            // 
            editBuildingToolStripMenuItem.Image = Properties.Resources.edit_32;
            editBuildingToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            editBuildingToolStripMenuItem.Name = "editBuildingToolStripMenuItem";
            editBuildingToolStripMenuItem.Size = new Size(196, 38);
            editBuildingToolStripMenuItem.Text = "تعديل المبنى";
            editBuildingToolStripMenuItem.Click += editBuildingToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(193, 6);
            // 
            // changeStatusToolStripMenuItem
            // 
            changeStatusToolStripMenuItem.Image = Properties.Resources.deactivate;
            changeStatusToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            changeStatusToolStripMenuItem.Name = "changeStatusToolStripMenuItem";
            changeStatusToolStripMenuItem.Size = new Size(196, 38);
            changeStatusToolStripMenuItem.Text = "تعطيل المبنى";
            changeStatusToolStripMenuItem.Click += changeBuildingStatusToolStripMenuItem_Click;
            // 
            // deleteBuildingToolStripMenuItem
            // 
            deleteBuildingToolStripMenuItem.Image = Properties.Resources.delete;
            deleteBuildingToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteBuildingToolStripMenuItem.Name = "deleteBuildingToolStripMenuItem";
            deleteBuildingToolStripMenuItem.Size = new Size(196, 38);
            deleteBuildingToolStripMenuItem.Text = "حذف المبنى";
            deleteBuildingToolStripMenuItem.Click += deleteBuildingToolStripMenuItem_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(172, 802);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 175;
            lblCount.Text = "???";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(80, 802);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(58, 20);
            label7.TabIndex = 174;
            label7.Text = "الإجمالي";
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(1026, 786);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(133, 54);
            btnClose.TabIndex = 6;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmBuildingsManagement
            // 
            AcceptButton = btnAddExpense;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(1204, 852);
            Controls.Add(lblCount);
            Controls.Add(label7);
            Controls.Add(btnClose);
            Controls.Add(panel41);
            Controls.Add(btnExportExcel);
            Controls.Add(btnAddExpense);
            Controls.Add(btnRefresh);
            Controls.Add(cbConstructionStatus);
            Controls.Add(label2);
            Controls.Add(cbStatus);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmBuildingsManagement";
            Text = "frmBuildingsManagement";
            Load += frmBuildingsManagement_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel41.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBuildings).EndInit();
            cmsBuildings.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private ComboBox cbStatus;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private ComboBox cbConstructionStatus;
        private Button btnExportExcel;
        private Button btnAddExpense;
        private Button btnRefresh;
        private Panel panel41;
        private DataGridView dgvBuildings;
        private Label lblCount;
        private Label label7;
        private Button btnClose;
        private ContextMenuStrip cmsBuildings;
        private ToolStripMenuItem addBuildingToolStripMenuItem;
        private ToolStripMenuItem editBuildingToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem changeStatusToolStripMenuItem;
        private ToolStripMenuItem deleteBuildingToolStripMenuItem;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private ToolStripMenuItem addApartmentToolStripMenuItem;
    }
}