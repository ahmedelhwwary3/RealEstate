namespace RealEstate.Contracts.RentalContracts
{
    partial class frmRentalInstallmentsManagement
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
            dtpMax = new DateTimePicker();
            label4 = new Label();
            dtpMin = new DateTimePicker();
            label5 = new Label();
            btnRefresh = new Button();
            label2 = new Label();
            dgvInstallments = new DataGridView();
            cmsSaleContracts = new ContextMenuStrip(components);
            toolStripMenuItem2 = new ToolStripSeparator();
            addReceiptToolStripMenuItem = new ToolStripMenuItem();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            cbBuildings = new ComboBox();
            cbPaymentStatus = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvInstallments).BeginInit();
            cmsSaleContracts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(1039, 301);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 185;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // dtpMax
            // 
            dtpMax.Location = new Point(143, 342);
            dtpMax.Name = "dtpMax";
            dtpMax.Size = new Size(319, 23);
            dtpMax.TabIndex = 184;
            dtpMax.ValueChanged += dtpMax_ValueChanged;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(470, 342);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 183;
            label4.Text = "إلى تاريخ";
            // 
            // dtpMin
            // 
            dtpMin.Location = new Point(551, 342);
            dtpMin.Name = "dtpMin";
            dtpMin.Size = new Size(319, 23);
            dtpMin.TabIndex = 182;
            dtpMin.ValueChanged += dtpMin_ValueChanged;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(878, 342);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 181;
            label5.Text = "من تاريخ";
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1117, 301);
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
            label2.Location = new Point(470, 241);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(256, 39);
            label2.TabIndex = 179;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة أقساط الإيجار";
            // 
            // dgvSaleInstallments
            // 
            dgvInstallments.AllowUserToAddRows = false;
            dgvInstallments.AllowUserToDeleteRows = false;
            dgvInstallments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstallments.ContextMenuStrip = cmsSaleContracts;
            dgvInstallments.Location = new Point(10, 374);
            dgvInstallments.Margin = new Padding(4, 3, 4, 3);
            dgvInstallments.Name = "dgvInstallments";
            dgvInstallments.ReadOnly = true;
            dgvInstallments.Size = new Size(1178, 407);
            dgvInstallments.TabIndex = 178;
            dgvInstallments.CellFormatting += dgvSaleInstallments_CellFormatting;
            dgvInstallments.DataBindingComplete += dgvSaleInstallments_DataBindingComplete;
            // 
            // cmsSaleContracts
            // 
            cmsSaleContracts.Items.AddRange(new ToolStripItem[] { toolStripMenuItem2, addReceiptToolStripMenuItem });
            cmsSaleContracts.Name = "cmsExpense";
            cmsSaleContracts.Size = new Size(197, 70);
            cmsSaleContracts.Opening += cmsSaleContracts_Opening;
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
            addReceiptToolStripMenuItem.Name = "addDueReceiptToolStripMenuItem";
            addReceiptToolStripMenuItem.Size = new Size(196, 38);
            addReceiptToolStripMenuItem.Text = "إضافة إيصال دفع";
            addReceiptToolStripMenuItem.Click += addReceiptToolStripMenuItem_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1000, 793);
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
            lblCount.Location = new Point(148, 809);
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
            label3.Location = new Point(56, 809);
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
            label1.Location = new Point(701, 311);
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
            cbBuildings.Location = new Point(93, 310);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbInvoices";
            cbBuildings.Size = new Size(240, 23);
            cbBuildings.TabIndex = 173;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // cbPaymentStatus
            // 
            cbPaymentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPaymentStatus.FormattingEnabled = true;
            cbPaymentStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbPaymentStatus.Location = new Point(386, 310);
            cbPaymentStatus.Margin = new Padding(4, 3, 4, 3);
            cbPaymentStatus.Name = "cbPaymentStatus";
            cbPaymentStatus.Size = new Size(240, 23);
            cbPaymentStatus.TabIndex = 172;
            cbPaymentStatus.SelectedIndexChanged += cbPaymentStatus_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(744, 310);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "أو اسم العميل أو الرقم أو رقم الشقة Id";
            txtFilterValue.Size = new Size(262, 23);
            txtFilterValue.TabIndex = 171;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.rent256;
            pictureBox1.Location = new Point(466, 12);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 170;
            pictureBox1.TabStop = false;
            // 
            // frmRentalInstallmentsManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1199, 844);
            Controls.Add(btnExportExcel);
            Controls.Add(dtpMax);
            Controls.Add(label4);
            Controls.Add(dtpMin);
            Controls.Add(label5);
            Controls.Add(btnRefresh);
            Controls.Add(label2);
            Controls.Add(dgvInstallments);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(cbBuildings);
            Controls.Add(cbPaymentStatus);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmRentalInstallmentsManagement";
            Text = "frmRentalInstallmentsManagement";
            Load += frmRentalInstallmentsManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInstallments).EndInit();
            cmsSaleContracts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExportExcel;
        private DateTimePicker dtpMax;
        private Label label4;
        private DateTimePicker dtpMin;
        private Label label5;
        private Button btnRefresh;
        private Label label2;
        private DataGridView dgvInstallments;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private Label label1;
        private ComboBox cbBuildings;
        private ComboBox cbPaymentStatus;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private ContextMenuStrip cmsSaleContracts;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem addReceiptToolStripMenuItem;
    }
}