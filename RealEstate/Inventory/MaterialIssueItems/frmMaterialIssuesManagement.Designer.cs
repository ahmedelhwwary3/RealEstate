namespace RealEstate.Inventory
{
    partial class frmMaterialIssuesManagement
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
            addInvoiceToolStripMenuItem = new ToolStripMenuItem();
            addItemToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            invoiceDetailsToolStripMenuItem = new ToolStripMenuItem();
            apartmentDetailsToolStripMenuItem = new ToolStripMenuItem();
            editItemToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            deleteItemToolStripMenuItem = new ToolStripMenuItem();
            deleteInvoiceToolStripMenuItem = new ToolStripMenuItem();
            dtpMax = new DateTimePicker();
            label5 = new Label();
            dtpMin = new DateTimePicker();
            label6 = new Label();
            btnExportExcel = new Button();
            btnRefresh = new Button();
            btnAdd = new Button();
            label2 = new Label();
            dgvIssuedtems = new DataGridView();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            cbBuildings = new ComboBox();
            cbApartments = new ComboBox();
            label1 = new Label();
            cmsItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIssuedtems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            // 
            // addItemToolStripMenuItem
            // 
            addItemToolStripMenuItem.Image = Properties.Resources.add32_;
            addItemToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addItemToolStripMenuItem.Name = "addItemToolStripMenuItem";
            addItemToolStripMenuItem.Size = new Size(166, 38);
            addItemToolStripMenuItem.Text = "إضافة صنف";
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
            // 
            // apartmentDetailsToolStripMenuItem
            // 
            apartmentDetailsToolStripMenuItem.Image = Properties.Resources.details32;
            apartmentDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            apartmentDetailsToolStripMenuItem.Name = "apartmentDetailsToolStripMenuItem";
            apartmentDetailsToolStripMenuItem.Size = new Size(166, 38);
            apartmentDetailsToolStripMenuItem.Text = "تفاصيل الصنف";
            // 
            // editItemToolStripMenuItem
            // 
            editItemToolStripMenuItem.Image = Properties.Resources.edit_32;
            editItemToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            editItemToolStripMenuItem.Name = "editItemToolStripMenuItem";
            editItemToolStripMenuItem.Size = new Size(166, 38);
            editItemToolStripMenuItem.Text = "تعديل الصنف";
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
            // 
            // deleteInvoiceToolStripMenuItem
            // 
            deleteInvoiceToolStripMenuItem.Image = Properties.Resources.delete;
            deleteInvoiceToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteInvoiceToolStripMenuItem.Name = "deleteInvoiceToolStripMenuItem";
            deleteInvoiceToolStripMenuItem.Size = new Size(166, 38);
            deleteInvoiceToolStripMenuItem.Text = "حذف الفاتورة";
            // 
            // dtpMax
            // 
            dtpMax.Location = new Point(118, 289);
            dtpMax.Name = "dtpMax";
            dtpMax.Size = new Size(319, 23);
            dtpMax.TabIndex = 257;
            dtpMax.ValueChanged += dtpMax_ValueChanged;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(445, 289);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 256;
            label5.Text = "إلى تاريخ";
            // 
            // dtpMin
            // 
            dtpMin.Location = new Point(532, 289);
            dtpMin.Name = "dtpMin";
            dtpMin.Size = new Size(319, 23);
            dtpMin.TabIndex = 255;
            dtpMin.ValueChanged += dtpMin_ValueChanged;
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(859, 289);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 254;
            label6.Text = "من تاريخ";
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(941, 277);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 252;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1030, 277);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 251;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAdd
            // 
            btnAdd.Image = Properties.Resources.add_new;
            btnAdd.Location = new Point(1119, 277);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(71, 64);
            btnAdd.TabIndex = 250;
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(478, 233);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(247, 39);
            label2.TabIndex = 249;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة صرف المواد";
            // 
            // dgvIssuedtems
            // 
            dgvIssuedtems.AllowUserToAddRows = false;
            dgvIssuedtems.AllowUserToDeleteRows = false;
            dgvIssuedtems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIssuedtems.ContextMenuStrip = cmsItems;
            dgvIssuedtems.Location = new Point(12, 347);
            dgvIssuedtems.Margin = new Padding(4, 3, 4, 3);
            dgvIssuedtems.Name = "dgvIssuedtems";
            dgvIssuedtems.ReadOnly = true;
            dgvIssuedtems.Size = new Size(1178, 439);
            dgvIssuedtems.TabIndex = 248;
            dgvIssuedtems.DataBindingComplete += dgvItems_DataBindingComplete;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1002, 798);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 247;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(150, 812);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 246;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(58, 812);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 245;
            label3.Text = "الإجمالي";
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(710, 317);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "بحث برقم الصرف";
            txtFilterValue.Size = new Size(212, 23);
            txtFilterValue.TabIndex = 242;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.material256;
            pictureBox1.Location = new Point(468, 4);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 241;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(631, 318);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 259;
            label4.Text = "العمارة";
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "None", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(375, 317);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(248, 23);
            cbBuildings.TabIndex = 258;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // cbApartments
            // 
            cbApartments.AllowDrop = true;
            cbApartments.DropDownStyle = ComboBoxStyle.DropDownList;
            cbApartments.FormattingEnabled = true;
            cbApartments.Location = new Point(13, 317);
            cbApartments.Margin = new Padding(4, 3, 4, 3);
            cbApartments.Name = "cbApartments";
            cbApartments.Size = new Size(269, 23);
            cbApartments.TabIndex = 260;
            cbApartments.SelectedIndexChanged += cbApartments_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(290, 318);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(42, 20);
            label1.TabIndex = 261;
            label1.Text = "الشقة";
            // 
            // frmMaterialIssuesManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 852);
            Controls.Add(cbApartments);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(cbBuildings);
            Controls.Add(dtpMax);
            Controls.Add(label5);
            Controls.Add(dtpMin);
            Controls.Add(label6);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(btnAdd);
            Controls.Add(label2);
            Controls.Add(dgvIssuedtems);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmMaterialIssuesManagement";
            Text = "frmMaterialIssue";
            Load += frmMaterialIssuesManagement_Load;
            cmsItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvIssuedtems).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip cmsItems;
        private ToolStripMenuItem addInvoiceToolStripMenuItem;
        private ToolStripMenuItem addItemToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem invoiceDetailsToolStripMenuItem;
        private ToolStripMenuItem apartmentDetailsToolStripMenuItem;
        private ToolStripMenuItem editItemToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem deleteItemToolStripMenuItem;
        private ToolStripMenuItem deleteInvoiceToolStripMenuItem;
        private DateTimePicker dtpMax;
        private Label label5;
        private DateTimePicker dtpMin;
        private Label label6;
        private Button btnExportExcel;
        private Button btnRefresh;
        private Button btnAdd;
        private Label label2;
        private DataGridView dgvIssuedtems;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private Label label4;
        private ComboBox cbBuildings;
        private ComboBox cbApartments;
        private Label label1;
    }
}