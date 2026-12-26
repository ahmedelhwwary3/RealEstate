namespace RealEstate.Inventory
{
    partial class frmInventoryItemsManagement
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
            cmsItems = new ContextMenuStrip(components);
            addToolStripMenuItem = new ToolStripMenuItem();
            detailsToolStripMenuItem = new ToolStripMenuItem();
            apartmentDetailsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            activationToolStripMenuItem = new ToolStripMenuItem();
            btnExportExcel = new Button();
            btnRefresh = new Button();
            btnAddItem = new Button();
            label2 = new Label();
            dgvItems = new DataGridView();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            cbCategory = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            cbStatus = new ComboBox();
            cmsItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // cmsItems
            // 
            cmsItems.Items.AddRange(new ToolStripItem[] { addToolStripMenuItem, detailsToolStripMenuItem, apartmentDetailsToolStripMenuItem, toolStripMenuItem1, deleteToolStripMenuItem, activationToolStripMenuItem });
            cmsItems.Name = "cmsExpense";
            cmsItems.Size = new Size(166, 200);
            cmsItems.Opening += cmsItems_Opening;
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.Image = Properties.Resources.add32_;
            addToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(165, 38);
            addToolStripMenuItem.Text = "إضافة صنف";
            addToolStripMenuItem.Click += addToolStripMenuItem_Click;
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Image = Properties.Resources.details32;
            detailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(165, 38);
            detailsToolStripMenuItem.Text = "تفاصيل الصنف";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // apartmentDetailsToolStripMenuItem
            // 
            apartmentDetailsToolStripMenuItem.Image = Properties.Resources.edit_32;
            apartmentDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            apartmentDetailsToolStripMenuItem.Name = "apartmentDetailsToolStripMenuItem";
            apartmentDetailsToolStripMenuItem.Size = new Size(165, 38);
            apartmentDetailsToolStripMenuItem.Text = "تعديل الصنف";
            apartmentDetailsToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(162, 6);
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Image = Properties.Resources.delete;
            deleteToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(165, 38);
            deleteToolStripMenuItem.Text = "حذف الصنف";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // activationToolStripMenuItem
            // 
            activationToolStripMenuItem.Image = Properties.Resources.deactivate;
            activationToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            activationToolStripMenuItem.Name = "activationToolStripMenuItem";
            activationToolStripMenuItem.Size = new Size(165, 38);
            activationToolStripMenuItem.Text = "تعطيل الصنف";
            activationToolStripMenuItem.Click += activationToolStripMenuItem_Click;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(942, 279);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 222;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1031, 279);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 221;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAddItem
            // 
            btnAddItem.Image = Properties.Resources.add_new;
            btnAddItem.Location = new Point(1120, 279);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(71, 64);
            btnAddItem.TabIndex = 220;
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddNewReciept_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(454, 235);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(293, 39);
            label2.TabIndex = 219;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة أصناف المخزون";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.ContextMenuStrip = cmsItems;
            dgvItems.Location = new Point(13, 349);
            dgvItems.Margin = new Padding(4, 3, 4, 3);
            dgvItems.Name = "dgvIssuedtems";
            dgvItems.ReadOnly = true;
            dgvItems.Size = new Size(1178, 439);
            dgvItems.TabIndex = 218;
            dgvItems.CellFormatting += dgvItems_CellFormatting;
            dgvItems.DataBindingComplete += dgvItems_DataBindingComplete;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1003, 800);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 217;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(151, 814);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 216;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(59, 814);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 215;
            label3.Text = "الإجمالي";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(590, 320);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 214;
            label1.Text = "بحث";
            // 
            // cbCategory
            // 
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.FormattingEnabled = true;
            cbCategory.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbCategory.Location = new Point(344, 320);
            cbCategory.Margin = new Padding(4, 3, 4, 3);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(195, 23);
            cbCategory.TabIndex = 212;
            cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(635, 320);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "اسم الصنف";
            txtFilterValue.Size = new Size(299, 23);
            txtFilterValue.TabIndex = 211;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.items256;
            pictureBox1.Location = new Point(469, 6);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 210;
            pictureBox1.TabStop = false;
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbStatus.Location = new Point(118, 320);
            cbStatus.Margin = new Padding(4, 3, 4, 3);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(195, 23);
            cbStatus.TabIndex = 223;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // frmItemsManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 852);
            Controls.Add(cbStatus);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(btnAddItem);
            Controls.Add(label2);
            Controls.Add(dgvItems);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cbCategory);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmItemsManagement";
            Text = "frmItemsManagement";
            Load += frmItemsManagement_Load;
            cmsItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip cmsItems;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private ToolStripMenuItem apartmentDetailsToolStripMenuItem;
        private DateTimePicker dtpMax;
        private Label label5;
        private DateTimePicker dtpMin;
        private Label label6;
        private Button btnExportExcel;
        private Button btnRefresh;
        private Button btnAddItem;
        private Label label2;
        private DataGridView dgvItems;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private Label label1;
        private ComboBox cbBuildings;
        private ComboBox cbCategory;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private ComboBox cbStatus;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem activationToolStripMenuItem;
    }
}