namespace RealEstate.Contracts
{
    partial class frmSalesContrantsManagement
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
            pictureBox1 = new PictureBox();
            lblCount = new Label();
            label7 = new Label();
            btnExportExcel = new Button();
            btnClose = new Button();
            panel41 = new Panel();
            dgvContracts = new DataGridView();
            cmsSaleContracts = new ContextMenuStrip(components);
            addToolStripMenuItem = new ToolStripMenuItem();
            detailsToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            addReceiptToolStripMenuItem = new ToolStripMenuItem();
            btnAddSaleContract = new Button();
            dtpMax = new DateTimePicker();
            label5 = new Label();
            dtpMin = new DateTimePicker();
            label6 = new Label();
            label4 = new Label();
            txtFilterValue = new TextBox();
            btnRefresh = new Button();
            label2 = new Label();
            label1 = new Label();
            cbBuildings = new ComboBox();
            label3 = new Label();
            cbPayementType = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel41.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContracts).BeginInit();
            cmsSaleContracts.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.contract_agreement256;
            pictureBox1.Location = new Point(448, 3);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 190;
            pictureBox1.TabStop = false;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(122, 868);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 189;
            lblCount.Text = "???";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(30, 868);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(58, 20);
            label7.TabIndex = 188;
            label7.Text = "الإجمالي";
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(859, 331);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 187;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(976, 852);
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
            panel41.Controls.Add(dgvContracts);
            panel41.Location = new Point(10, 405);
            panel41.Name = "panel41";
            panel41.Size = new Size(1111, 441);
            panel41.TabIndex = 185;
            // 
            // dgvContracts
            // 
            dgvContracts.AllowUserToAddRows = false;
            dgvContracts.AllowUserToDeleteRows = false;
            dgvContracts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContracts.ContextMenuStrip = cmsSaleContracts;
            dgvContracts.Dock = DockStyle.Fill;
            dgvContracts.Location = new Point(0, 0);
            dgvContracts.Margin = new Padding(4, 3, 4, 3);
            dgvContracts.Name = "dgvContracts";
            dgvContracts.ReadOnly = true;
            dgvContracts.Size = new Size(1109, 439);
            dgvContracts.TabIndex = 138;
            dgvContracts.CellFormatting += dgvSaleContracts_CellFormatting;
            dgvContracts.DataBindingComplete += dgvSaleContracts_DataBindingComplete;
            // 
            // cmsSaleContracts
            // 
            cmsSaleContracts.Items.AddRange(new ToolStripItem[] { addToolStripMenuItem, detailsToolStripMenuItem, editToolStripMenuItem, toolStripMenuItem1, deleteToolStripMenuItem, toolStripMenuItem2, addReceiptToolStripMenuItem });
            cmsSaleContracts.Name = "cmsExpense";
            cmsSaleContracts.Size = new Size(197, 228);
            cmsSaleContracts.Opening += cmsSaleContracts_Opening;
            // 
            // addToolStripMenuItem
            // 
            addToolStripMenuItem.Image = Properties.Resources.add32_;
            addToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addToolStripMenuItem.Name = "addToolStripMenuItem";
            addToolStripMenuItem.Size = new Size(196, 38);
            addToolStripMenuItem.Text = "إضافة عقد";
            addToolStripMenuItem.Click += addToolStripMenuItem_Click;
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Image = Properties.Resources.details32;
            detailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(196, 38);
            detailsToolStripMenuItem.Text = "تفاصيل العقد";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Image = Properties.Resources.edit_32;
            editToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(196, 38);
            editToolStripMenuItem.Text = "تعديل العقد";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(193, 6);
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Image = Properties.Resources.delete;
            deleteToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(196, 38);
            deleteToolStripMenuItem.Text = "حذف العقد";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(193, 6);
            // 
            // addReceiptToolStripMenuItem
            // 
            addReceiptToolStripMenuItem.Image = Properties.Resources.payment;
            addReceiptToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addReceiptToolStripMenuItem.Name = "addReceiptToolStripMenuItem";
            addReceiptToolStripMenuItem.Size = new Size(196, 38);
            addReceiptToolStripMenuItem.Text = "إضافة إيصال دفع";
            addReceiptToolStripMenuItem.Click += addReceiptToolStripMenuItem_Click;
            // 
            // btnAddSaleContract
            // 
            btnAddSaleContract.AllowDrop = true;
            btnAddSaleContract.Image = Properties.Resources.add_new;
            btnAddSaleContract.Location = new Point(954, 331);
            btnAddSaleContract.Name = "btnAddSaleContract";
            btnAddSaleContract.Size = new Size(71, 64);
            btnAddSaleContract.TabIndex = 184;
            btnAddSaleContract.UseVisualStyleBackColor = true;
            btnAddSaleContract.Click += btnAddExpense_Click;
            // 
            // dtpMax
            // 
            dtpMax.Location = new Point(30, 350);
            dtpMax.Name = "dtpMax";
            dtpMax.Size = new Size(319, 23);
            dtpMax.TabIndex = 183;
            dtpMax.ValueChanged += dtpEnd_ValueChanged;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(357, 350);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 182;
            label5.Text = "إلى تاريخ";
            // 
            // dtpMin
            // 
            dtpMin.Location = new Point(444, 350);
            dtpMin.Name = "dtpMin";
            dtpMin.Size = new Size(319, 23);
            dtpMin.TabIndex = 181;
            dtpMin.ValueChanged += dtpStart_ValueChanged;
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(771, 350);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 180;
            label6.Text = "من تاريخ";
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(1066, 297);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(35, 20);
            label4.TabIndex = 179;
            label4.Text = "بحث";
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(770, 296);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "رقم العقد أو اسم العميل أو الرقم القومي";
            txtFilterValue.Size = new Size(288, 23);
            txtFilterValue.TabIndex = 176;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1049, 331);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 175;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(464, 237);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(213, 39);
            label2.TabIndex = 174;
            label2.Tag = "";
            label2.Text = "إدارة عقود البيع";
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(696, 296);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 173;
            label1.Text = "العمارة";
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(400, 296);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbInvoices";
            cbBuildings.Size = new Size(288, 23);
            cbBuildings.TabIndex = 172;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(326, 297);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 192;
            label3.Text = "نوع الدفع";
            // 
            // cbPayementType
            // 
            cbPayementType.AllowDrop = true;
            cbPayementType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPayementType.FormattingEnabled = true;
            cbPayementType.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbPayementType.Location = new Point(30, 296);
            cbPayementType.Margin = new Padding(4, 3, 4, 3);
            cbPayementType.Name = "cbPayementType";
            cbPayementType.Size = new Size(288, 23);
            cbPayementType.TabIndex = 191;
            cbPayementType.SelectedIndexChanged += cbPayementType_SelectedIndexChanged;
            // 
            // frmSalesContrantsManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1135, 912);
            Controls.Add(label3);
            Controls.Add(cbPayementType);
            Controls.Add(pictureBox1);
            Controls.Add(lblCount);
            Controls.Add(label7);
            Controls.Add(btnExportExcel);
            Controls.Add(btnClose);
            Controls.Add(panel41);
            Controls.Add(btnAddSaleContract);
            Controls.Add(dtpMax);
            Controls.Add(label5);
            Controls.Add(dtpMin);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(txtFilterValue);
            Controls.Add(btnRefresh);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbBuildings);
            Name = "frmSalesContrantsManagement";
            Text = "frmContrants";
            Load += frmSalesContrants_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel41.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvContracts).EndInit();
            cmsSaleContracts.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblCount;
        private Label label7;
        private Button btnExportExcel;
        private Button btnClose;
        private Panel panel41;
        private DataGridView dgvContracts;
        private Button btnAddSaleContract;
        private DateTimePicker dtpMax;
        private Label label5;
        private DateTimePicker dtpMin;
        private Label label6;
        private Label label4;
        private TextBox txtFilterValue;
        private Button btnRefresh;
        private Label label2;
        private Label label1;
        private ComboBox cbBuildings;
        private ContextMenuStrip cmsSaleContracts;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private Label label3;
        private ComboBox cbPayementType;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem addReceiptToolStripMenuItem;
    }
}