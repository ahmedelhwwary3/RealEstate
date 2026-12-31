namespace RealEstate.Inventory
{
    partial class frmPurchasedItemsManagement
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
            cbStatus = new ComboBox();
            btnExportExcel = new Button();
            btnRefresh = new Button();
            btnAddInvoice = new Button();
            label2 = new Label();
            dgvItems = new DataGridView();
            cmsItems = new ContextMenuStrip(components);
            addInvoiceToolStripMenuItem = new ToolStripMenuItem();
            addItemToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            invoiceDetailsToolStripMenuItem = new ToolStripMenuItem();
            apartmentDetailsToolStripMenuItem = new ToolStripMenuItem();
            editItemToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            deleteItemToolStripMenuItem = new ToolStripMenuItem();
            deleteInvoiceToolStripMenuItem = new ToolStripMenuItem();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            cbCategory = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            dtpMax = new DateTimePicker();
            label5 = new Label();
            dtpMin = new DateTimePicker();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            cmsItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbStatus.Location = new Point(118, 317);
            cbStatus.Margin = new Padding(4, 3, 4, 3);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(195, 23);
            cbStatus.TabIndex = 236;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(942, 276);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 235;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1031, 276);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 234;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAddInvoice
            // 
            btnAddInvoice.Image = Properties.Resources.add_new;
            btnAddInvoice.Location = new Point(1120, 276);
            btnAddInvoice.Name = "btnAddInvoice";
            btnAddInvoice.Size = new Size(71, 64);
            btnAddInvoice.TabIndex = 233;
            btnAddInvoice.UseVisualStyleBackColor = true;
            btnAddInvoice.Click += btnAddItem_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(451, 232);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(299, 39);
            label2.TabIndex = 232;
            label2.Tag = "MainTitle";
            label2.Text = "سجلات شراء الأصناف";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.ContextMenuStrip = cmsItems;
            dgvItems.Location = new Point(13, 346);
            dgvItems.Margin = new Padding(4, 3, 4, 3);
            dgvItems.Name = "dgvIssuedtems";
            dgvItems.ReadOnly = true;
            dgvItems.Size = new Size(1178, 439);
            dgvItems.TabIndex = 231;
            dgvItems.CellFormatting += dgvItems_CellFormatting;
            dgvItems.DataBindingComplete += dgvItems_DataBindingComplete;
            // 
            // cmsItems
            // 
            cmsItems.Items.AddRange(new ToolStripItem[] { addInvoiceToolStripMenuItem, addItemToolStripMenuItem, toolStripMenuItem2, invoiceDetailsToolStripMenuItem, apartmentDetailsToolStripMenuItem, editItemToolStripMenuItem, toolStripMenuItem1, deleteItemToolStripMenuItem, deleteInvoiceToolStripMenuItem });
            cmsItems.Name = "cmsExpense";
            cmsItems.Size = new Size(167, 282);
            cmsItems.Opening += cmsItems_Opening;
            // 
            // addInvoiceToolStripMenuItem
            // 
            addInvoiceToolStripMenuItem.Image = Properties.Resources.add32_;
            addInvoiceToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addInvoiceToolStripMenuItem.Name = "addInvoiceToolStripMenuItem";
            addInvoiceToolStripMenuItem.Size = new Size(166, 38);
            addInvoiceToolStripMenuItem.Text = "إضافة فاتورة";
            addInvoiceToolStripMenuItem.Click += addToolStripMenuItem_Click;
            // 
            // addItemToolStripMenuItem
            // 
            addItemToolStripMenuItem.Image = Properties.Resources.add32_;
            addItemToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addItemToolStripMenuItem.Name = "addItemToolStripMenuItem";
            addItemToolStripMenuItem.Size = new Size(166, 38);
            addItemToolStripMenuItem.Text = "إضافة صنف";
            addItemToolStripMenuItem.Click += addItemToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(163, 6);
            // 
            // invoiceDetailsToolStripMenuItem
            // 
            invoiceDetailsToolStripMenuItem.Image = Properties.Resources.details32;
            invoiceDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            invoiceDetailsToolStripMenuItem.Name = "invoiceDetailsToolStripMenuItem";
            invoiceDetailsToolStripMenuItem.Size = new Size(166, 38);
            invoiceDetailsToolStripMenuItem.Text = "تفاصيل الفاتورة";
            invoiceDetailsToolStripMenuItem.Click += invoiceDetailsToolStripMenuItem_Click;
            // 
            // apartmentDetailsToolStripMenuItem
            // 
            apartmentDetailsToolStripMenuItem.Image = Properties.Resources.details32;
            apartmentDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            apartmentDetailsToolStripMenuItem.Name = "apartmentDetailsToolStripMenuItem";
            apartmentDetailsToolStripMenuItem.Size = new Size(166, 38);
            apartmentDetailsToolStripMenuItem.Text = "تفاصيل الصنف";
            apartmentDetailsToolStripMenuItem.Click += itemDetailsToolStripMenuItem_Click;
            // 
            // editItemToolStripMenuItem
            // 
            editItemToolStripMenuItem.Image = Properties.Resources.edit_32;
            editItemToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            editItemToolStripMenuItem.Name = "editItemToolStripMenuItem";
            editItemToolStripMenuItem.Size = new Size(166, 38);
            editItemToolStripMenuItem.Text = "تعديل الصنف";
            editItemToolStripMenuItem.Click += editItemToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(163, 6);
            // 
            // deleteItemToolStripMenuItem
            // 
            deleteItemToolStripMenuItem.Image = Properties.Resources.delete;
            deleteItemToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteItemToolStripMenuItem.Name = "deleteItemToolStripMenuItem";
            deleteItemToolStripMenuItem.Size = new Size(166, 38);
            deleteItemToolStripMenuItem.Text = "حذف الصنف";
            deleteItemToolStripMenuItem.Click += deleteItemToolStripMenuItem_Click;
            // 
            // deleteInvoiceToolStripMenuItem
            // 
            deleteInvoiceToolStripMenuItem.Image = Properties.Resources.delete;
            deleteInvoiceToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteInvoiceToolStripMenuItem.Name = "deleteInvoiceToolStripMenuItem";
            deleteInvoiceToolStripMenuItem.Size = new Size(166, 38);
            deleteInvoiceToolStripMenuItem.Text = "حذف الفاتورة";
            deleteInvoiceToolStripMenuItem.Click += deleteInvoiceToolStripMenuItem_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1003, 797);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 230;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(151, 811);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 229;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(59, 811);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 228;
            label3.Text = "الإجمالي";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(590, 317);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 227;
            label1.Text = "بحث";
            // 
            // cbCategory
            // 
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.FormattingEnabled = true;
            cbCategory.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbCategory.Location = new Point(344, 317);
            cbCategory.Margin = new Padding(4, 3, 4, 3);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(195, 23);
            cbCategory.TabIndex = 226;
            cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(635, 317);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "  المورد أو رقمه أو هاتفه أو رقمه القومي Id اسم الصنف أو";
            txtFilterValue.Size = new Size(299, 23);
            txtFilterValue.TabIndex = 225;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.batches256;
            pictureBox1.Location = new Point(469, 3);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 224;
            pictureBox1.TabStop = false;
            // 
            // dtpMax
            // 
            dtpMax.Location = new Point(119, 288);
            dtpMax.Name = "dtpMax";
            dtpMax.Size = new Size(319, 23);
            dtpMax.TabIndex = 240;
            dtpMax.ValueChanged += dtpMax_ValueChanged;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(446, 288);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 239;
            label5.Text = "إلى تاريخ";
            // 
            // dtpMin
            // 
            dtpMin.Location = new Point(533, 288);
            dtpMin.Name = "dtpMin";
            dtpMin.Size = new Size(319, 23);
            dtpMin.TabIndex = 238;
            dtpMin.ValueChanged += dtpMin_ValueChanged;
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(860, 288);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 237;
            label6.Text = "من تاريخ";
            // 
            // frmPurchasedItemsManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 852);
            Controls.Add(dtpMax);
            Controls.Add(label5);
            Controls.Add(dtpMin);
            Controls.Add(label6);
            Controls.Add(cbStatus);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(btnAddInvoice);
            Controls.Add(label2);
            Controls.Add(dgvItems);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cbCategory);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmPurchasedItemsManagement";
            Text = "frmPurchasedItemsManagement";
            Load += frmPurchasedItemsManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            cmsItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbStatus;
        private Button btnExportExcel;
        private Button btnRefresh;
        private Button btnAddInvoice;
        private Label label2;
        private DataGridView dgvItems;
        private ContextMenuStrip cmsItems;
        private ToolStripMenuItem addInvoiceToolStripMenuItem;
        private ToolStripMenuItem invoiceDetailsToolStripMenuItem;
        private ToolStripMenuItem apartmentDetailsToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem deleteItemToolStripMenuItem;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private Label label1;
        private ComboBox cbCategory;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private DateTimePicker dtpMax;
        private Label label5;
        private DateTimePicker dtpMin;
        private Label label6;
        private ToolStripMenuItem editItemToolStripMenuItem;
        private ToolStripMenuItem deleteInvoiceToolStripMenuItem;
        private ToolStripMenuItem addItemToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
    }
}