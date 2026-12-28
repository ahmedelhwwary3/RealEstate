namespace RealEstate.Contracts
{
    partial class frmRentalContractsManagement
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
            btnExportExcel = new Button();
            btnRefresh = new Button();
            label2 = new Label();
            dgvContracts = new DataGridView();
            cmsContracts = new ContextMenuStrip(components);
            addToolStripMenuItem = new ToolStripMenuItem();
            detailsToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            changeStatusToolStripMenuItem = new ToolStripMenuItem();
            deliverToolStripMenuItem = new ToolStripMenuItem();
            returnToolStripMenuItem = new ToolStripMenuItem();
            settleDepositToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            terminateToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            cbBuildings = new ComboBox();
            cbContractStatus = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            btnAddRentalContract = new Button();
            addReceiptToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvContracts).BeginInit();
            cmsContracts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(1042, 296);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 185;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1120, 296);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 180;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(479, 236);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(244, 39);
            label2.TabIndex = 179;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة عقود الإيجار";
            // 
            // dgvContracts
            // 
            dgvContracts.AllowUserToAddRows = false;
            dgvContracts.AllowUserToDeleteRows = false;
            dgvContracts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContracts.ContextMenuStrip = cmsContracts;
            dgvContracts.Location = new Point(13, 369);
            dgvContracts.Margin = new Padding(4, 3, 4, 3);
            dgvContracts.Name = "dgvContracts";
            dgvContracts.ReadOnly = true;
            dgvContracts.Size = new Size(1178, 407);
            dgvContracts.TabIndex = 178;
            dgvContracts.CellFormatting += dgvRentalContracts_CellFormatting;
            dgvContracts.DataBindingComplete += dgvRentalContracts_DataBindingComplete;
            // 
            // cmsContracts
            // 
            cmsContracts.Items.AddRange(new ToolStripItem[] { addToolStripMenuItem, detailsToolStripMenuItem, editToolStripMenuItem, toolStripMenuItem1, changeStatusToolStripMenuItem, deleteToolStripMenuItem, addReceiptToolStripMenuItem });
            cmsContracts.Name = "cmsExpense";
            cmsContracts.Size = new Size(197, 260);
            cmsContracts.Opening += cmsSaleContracts_Opening;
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
            editToolStripMenuItem.Text = "تعديل بيانات العقد";
            editToolStripMenuItem.Click += editToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(193, 6);
            // 
            // changeStatusToolStripMenuItem
            // 
            changeStatusToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { deliverToolStripMenuItem, returnToolStripMenuItem, settleDepositToolStripMenuItem, toolStripMenuItem2, terminateToolStripMenuItem });
            changeStatusToolStripMenuItem.Image = Properties.Resources.loading32;
            changeStatusToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            changeStatusToolStripMenuItem.Name = "changeStatusToolStripMenuItem";
            changeStatusToolStripMenuItem.Size = new Size(196, 38);
            changeStatusToolStripMenuItem.Text = "تغيير حالة العقد";
            // 
            // deliverToolStripMenuItem
            // 
            deliverToolStripMenuItem.Name = "deliverToolStripMenuItem";
            deliverToolStripMenuItem.Size = new Size(191, 22);
            deliverToolStripMenuItem.Text = "تسليم الشقة للعميل";
            deliverToolStripMenuItem.Click += changeStatusToolStripMenuItem_Click;
            // 
            // returnToolStripMenuItem
            // 
            returnToolStripMenuItem.Name = "returnToolStripMenuItem";
            returnToolStripMenuItem.Size = new Size(191, 22);
            returnToolStripMenuItem.Text = "استلام الشقة من العميل";
            returnToolStripMenuItem.Click += changeStatusToolStripMenuItem_Click;
            // 
            // settleDepositToolStripMenuItem
            // 
            settleDepositToolStripMenuItem.Name = "settleDepositToolStripMenuItem";
            settleDepositToolStripMenuItem.Size = new Size(191, 22);
            settleDepositToolStripMenuItem.Text = "تسوية مبلغ التأمين";
            settleDepositToolStripMenuItem.Click += changeStatusToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(188, 6);
            // 
            // terminateToolStripMenuItem
            // 
            terminateToolStripMenuItem.Image = Properties.Resources.Close_64;
            terminateToolStripMenuItem.Name = "terminateToolStripMenuItem";
            terminateToolStripMenuItem.Size = new Size(191, 22);
            terminateToolStripMenuItem.Text = "إيقاف العقد مبكرا";
            terminateToolStripMenuItem.Click += changeStatusToolStripMenuItem_Click;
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
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1003, 788);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 177;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(151, 804);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 176;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(59, 804);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 175;
            label3.Text = "الإجمالي";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(586, 338);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 174;
            label1.Text = "بحث";
            // 
            // cbBuildings
            // 
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(16, 337);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbInvoices";
            cbBuildings.Size = new Size(240, 23);
            cbBuildings.TabIndex = 173;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // cbContractStatus
            // 
            cbContractStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbContractStatus.FormattingEnabled = true;
            cbContractStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbContractStatus.Location = new Point(309, 337);
            cbContractStatus.Margin = new Padding(4, 3, 4, 3);
            cbContractStatus.Name = "cbContractStatus";
            cbContractStatus.Size = new Size(240, 23);
            cbContractStatus.TabIndex = 172;
            cbContractStatus.SelectedIndexChanged += cbContractStatus_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(629, 337);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "العقد Id العميل أو Id اسم العميل أو رقم الشقة أو الهاتف أو";
            txtFilterValue.Size = new Size(304, 23);
            txtFilterValue.TabIndex = 171;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.rental;
            pictureBox1.Location = new Point(469, 7);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 170;
            pictureBox1.TabStop = false;
            // 
            // btnAddRentalContract
            // 
            btnAddRentalContract.AllowDrop = true;
            btnAddRentalContract.Image = Properties.Resources.add_new;
            btnAddRentalContract.Location = new Point(964, 296);
            btnAddRentalContract.Name = "btnAddRentalContract";
            btnAddRentalContract.Size = new Size(71, 64);
            btnAddRentalContract.TabIndex = 186;
            btnAddRentalContract.UseVisualStyleBackColor = true;
            btnAddRentalContract.Click += btnAddRentalContract_Click;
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
            // frmRentalContractsManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 852);
            Controls.Add(btnAddRentalContract);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(label2);
            Controls.Add(dgvContracts);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cbBuildings);
            Controls.Add(cbContractStatus);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmRentalContractsManagement";
            Text = "frmRentalContractsManagement";
            Load += frmRentalContractsManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvContracts).EndInit();
            cmsContracts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExportExcel;
        private Button btnRefresh;
        private Label label2;
        private DataGridView dgvContracts;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private Label label1;
        private ComboBox cbBuildings;
        private ComboBox cbContractStatus;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private Button btnAddRentalContract;
        private ContextMenuStrip cmsContracts;
        private ToolStripMenuItem addToolStripMenuItem;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ToolStripMenuItem changeStatusToolStripMenuItem;
        private ToolStripMenuItem deliverToolStripMenuItem;
        private ToolStripMenuItem returnToolStripMenuItem;
        private ToolStripMenuItem settleDepositToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem terminateToolStripMenuItem;
        private ToolStripMenuItem addReceiptToolStripMenuItem;
    }
}