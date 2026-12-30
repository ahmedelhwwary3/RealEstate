namespace RealEstate.Contracts
{
    partial class frmSaleInstallmentsManagement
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
            label2 = new Label();
            dgvInstallments = new DataGridView();
            cmsSaleContracts = new ContextMenuStrip(components);
            toolStripMenuItem2 = new ToolStripSeparator();
            addReceiptToolStripMenuItem = new ToolStripMenuItem();
            contractDetailsToolStripMenuItem = new ToolStripMenuItem();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            cbBuildings = new ComboBox();
            cbPaymentStatus = new ComboBox();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            dtpMax = new DateTimePicker();
            label4 = new Label();
            dtpMin = new DateTimePicker();
            label5 = new Label();
            btnExportExcel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvInstallments).BeginInit();
            cmsSaleContracts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(1120, 301);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 5;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(486, 241);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(225, 39);
            label2.TabIndex = 34;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة أقساط البيع";
            // 
            // dgvInstallments
            // 
            dgvInstallments.AllowUserToAddRows = false;
            dgvInstallments.AllowUserToDeleteRows = false;
            dgvInstallments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInstallments.ContextMenuStrip = cmsSaleContracts;
            dgvInstallments.Location = new Point(13, 374);
            dgvInstallments.Margin = new Padding(4, 3, 4, 3);
            dgvInstallments.Name = "dgvInstallments";
            dgvInstallments.ReadOnly = true;
            dgvInstallments.Size = new Size(1178, 407);
            dgvInstallments.TabIndex = 33;
            dgvInstallments.CellFormatting += dgvUsers_CellFormatting;
            dgvInstallments.DataBindingComplete += dgvUsers_DataBindingComplete;
            // 
            // cmsSaleContracts
            // 
            cmsSaleContracts.Items.AddRange(new ToolStripItem[] { toolStripMenuItem2, addReceiptToolStripMenuItem, contractDetailsToolStripMenuItem });
            cmsSaleContracts.Name = "cmsExpense";
            cmsSaleContracts.Size = new Size(230, 108);
            cmsSaleContracts.Opening += cmsSaleContracts_Opening;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(226, 6);
            // 
            // addReceiptToolStripMenuItem
            // 
            addReceiptToolStripMenuItem.Image = Properties.Resources.payment;
            addReceiptToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addReceiptToolStripMenuItem.Name = "addDueReceiptToolStripMenuItem";
            addReceiptToolStripMenuItem.Size = new Size(229, 38);
            addReceiptToolStripMenuItem.Text = "إضافة إيصال الدفع المستحق";
            addReceiptToolStripMenuItem.Click += addDueReceiptToolStripMenuItem_Click;
            // 
            // contractDetailsToolStripMenuItem
            // 
            contractDetailsToolStripMenuItem.Image = Properties.Resources.details32;
            contractDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            contractDetailsToolStripMenuItem.Name = "contractDetailsToolStripMenuItem";
            contractDetailsToolStripMenuItem.Size = new Size(229, 38);
            contractDetailsToolStripMenuItem.Text = "تفاصيل العقد";
            contractDetailsToolStripMenuItem.Click += contractDetailsToolStripMenuItem_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1003, 793);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 7;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(151, 809);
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
            label3.Location = new Point(59, 809);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 30;
            label3.Text = "الإجمالي";
            // 
            // cbBuildings
            // 
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(146, 310);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(240, 23);
            cbBuildings.TabIndex = 1;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // cbPaymentStatus
            // 
            cbPaymentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPaymentStatus.FormattingEnabled = true;
            cbPaymentStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbPaymentStatus.Location = new Point(457, 310);
            cbPaymentStatus.Margin = new Padding(4, 3, 4, 3);
            cbPaymentStatus.Name = "cbPaymentStatus";
            cbPaymentStatus.Size = new Size(240, 23);
            cbPaymentStatus.TabIndex = 0;
            cbPaymentStatus.SelectedIndexChanged += cbPaymentStatus_SelectedIndexChanged;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(741, 310);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "العميل أو اسمه أو رقمه أو رقم الشقة Id بحث ب";
            txtFilterValue.Size = new Size(262, 23);
            txtFilterValue.TabIndex = 2;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.installments256;
            pictureBox1.Location = new Point(469, 12);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 25;
            pictureBox1.TabStop = false;
            // 
            // dtpMax
            // 
            dtpMax.Location = new Point(146, 341);
            dtpMax.Name = "dtpMax";
            dtpMax.Size = new Size(319, 23);
            dtpMax.TabIndex = 4;
            dtpMax.ValueChanged += dtpMax_ValueChanged;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(473, 342);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 163;
            label4.Text = "إلى تاريخ";
            // 
            // dtpMin
            // 
            dtpMin.Location = new Point(613, 341);
            dtpMin.Name = "dtpMin";
            dtpMin.Size = new Size(319, 23);
            dtpMin.TabIndex = 3;
            dtpMin.ValueChanged += dtpMin_ValueChanged;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(940, 342);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 161;
            label5.Text = "من تاريخ";
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(1042, 301);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 6;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // frmSaleInstallmentsManagement
            // 
            AcceptButton = btnRefresh;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(1204, 852);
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
            Controls.Add(cbBuildings);
            Controls.Add(cbPaymentStatus);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmSaleInstallmentsManagement";
            Text = "frmInstallmentsContracts";
            Load += frmSaleInstallmentsManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInstallments).EndInit();
            cmsSaleContracts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRefresh;
        private Button btnAddNewUser;
        private Label label2;
        private DataGridView dgvInstallments;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private ComboBox cbBuildings;
        private ComboBox cbPaymentStatus;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private DateTimePicker dtpMax;
        private Label label4;
        private DateTimePicker dtpMin;
        private Label label5;
        private Button btnExportExcel;
        private ContextMenuStrip cmsSaleContracts;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem addReceiptToolStripMenuItem;
        private ToolStripMenuItem contractDetailsToolStripMenuItem;
    }
}