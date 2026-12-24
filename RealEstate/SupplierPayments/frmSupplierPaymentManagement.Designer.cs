namespace RealEstate.SupplierPayments
{
    partial class frmSupplierPaymentManagement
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
            btnAddNewReciept = new Button();
            label2 = new Label();
            dgvPaymentAllocations = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            addPaymentToolStripMenuItem = new ToolStripMenuItem();
            deletePaymentToolStripMenuItem = new ToolStripMenuItem();
            btnClose = new Button();
            lblCount = new Label();
            label3 = new Label();
            label1 = new Label();
            txtFilterValue = new TextBox();
            pictureBox1 = new PictureBox();
            dtpMax = new DateTimePicker();
            label5 = new Label();
            dtpMin = new DateTimePicker();
            label6 = new Label();
            cbPaymentStatus = new ComboBox();
            addInvoiceToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            ((System.ComponentModel.ISupportInitialize)dgvPaymentAllocations).BeginInit();
            contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            btnExportExcel.TabIndex = 201;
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
            btnRefresh.TabIndex = 200;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAddNewReciept
            // 
            btnAddNewReciept.Image = Properties.Resources.add_new;
            btnAddNewReciept.Location = new Point(1120, 276);
            btnAddNewReciept.Name = "btnAddNewReciept";
            btnAddNewReciept.Size = new Size(71, 64);
            btnAddNewReciept.TabIndex = 199;
            btnAddNewReciept.UseVisualStyleBackColor = true;
            btnAddNewReciept.Click += btnAddNewReciept_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(443, 233);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(318, 39);
            label2.TabIndex = 198;
            label2.Tag = "MainTitle";
            label2.Text = "إدارة مدفوعات الموردين";
            // 
            // dgvPaymentAllocations
            // 
            dgvPaymentAllocations.AllowUserToAddRows = false;
            dgvPaymentAllocations.AllowUserToDeleteRows = false;
            dgvPaymentAllocations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPaymentAllocations.ContextMenuStrip = contextMenuStrip1;
            dgvPaymentAllocations.Location = new Point(13, 346);
            dgvPaymentAllocations.Margin = new Padding(4, 3, 4, 3);
            dgvPaymentAllocations.Name = "dgvPaymentAllocations";
            dgvPaymentAllocations.ReadOnly = true;
            dgvPaymentAllocations.Size = new Size(1178, 439);
            dgvPaymentAllocations.TabIndex = 197;
            dgvPaymentAllocations.CellFormatting += dgvPayments_CellFormatting;
            dgvPaymentAllocations.DataBindingComplete += dgvPayments_DataBindingComplete;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { addPaymentToolStripMenuItem, addInvoiceToolStripMenuItem, toolStripMenuItem1, deletePaymentToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(197, 146);
            contextMenuStrip1.Opening += contextMenuStrip1_Opening;
            // 
            // addPaymentToolStripMenuItem
            // 
            addPaymentToolStripMenuItem.Image = Properties.Resources.add32_;
            addPaymentToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addPaymentToolStripMenuItem.Name = "addPaymentToolStripMenuItem";
            addPaymentToolStripMenuItem.Size = new Size(196, 38);
            addPaymentToolStripMenuItem.Text = "إضافة دفعة للفاتورة";
            addPaymentToolStripMenuItem.Click += addPaymentToolStripMenuItem_Click;
            // 
            // deletePaymentToolStripMenuItem
            // 
            deletePaymentToolStripMenuItem.Image = Properties.Resources.delete;
            deletePaymentToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deletePaymentToolStripMenuItem.Name = "deletePaymentToolStripMenuItem";
            deletePaymentToolStripMenuItem.Size = new Size(196, 38);
            deletePaymentToolStripMenuItem.Text = "حذف الدفعة";
            deletePaymentToolStripMenuItem.Click += deletePaymentToolStripMenuItem_Click;
            // 
            // btnClose
            // 
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(1003, 797);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 47);
            btnClose.TabIndex = 196;
            btnClose.Text = "إغلاق";
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(151, 811);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 195;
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
            label3.TabIndex = 194;
            label3.Text = "الإجمالي";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(573, 319);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 193;
            label1.Text = "بحث";
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(618, 319);
            txtFilterValue.Margin = new Padding(4, 3, 4, 3);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.PlaceholderText = "المورد أو اسمه أو الهاتف أو رقم الإيصال أو الرقم القومي Id";
            txtFilterValue.Size = new Size(299, 23);
            txtFilterValue.TabIndex = 190;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.payments256;
            pictureBox1.Location = new Point(469, 4);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(265, 226);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 189;
            pictureBox1.TabStop = false;
            // 
            // dtpMax
            // 
            dtpMax.Location = new Point(113, 291);
            dtpMax.Name = "dtpMax";
            dtpMax.Size = new Size(319, 23);
            dtpMax.TabIndex = 205;
            dtpMax.ValueChanged += dtpMax_ValueChanged;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(440, 291);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 204;
            label5.Text = "إلى تاريخ";
            // 
            // dtpMin
            // 
            dtpMin.Location = new Point(527, 291);
            dtpMin.Name = "dtpMin";
            dtpMin.Size = new Size(319, 23);
            dtpMin.TabIndex = 203;
            dtpMin.ValueChanged += dtpMin_ValueChanged;
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(854, 291);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 202;
            label6.Text = "من تاريخ";
            // 
            // cbPaymentStatus
            // 
            cbPaymentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPaymentStatus.FormattingEnabled = true;
            cbPaymentStatus.Items.AddRange(new object[] { "All", "Yes", "No" });
            cbPaymentStatus.Location = new Point(237, 318);
            cbPaymentStatus.Margin = new Padding(4, 3, 4, 3);
            cbPaymentStatus.Name = "cbPaymentStatus";
            cbPaymentStatus.Size = new Size(195, 23);
            cbPaymentStatus.TabIndex = 206;
            cbPaymentStatus.SelectedIndexChanged += cbPaymentStatus_SelectedIndexChanged;
            // 
            // addInvoiceToolStripMenuItem
            // 
            addInvoiceToolStripMenuItem.Image = Properties.Resources.invoice;
            addInvoiceToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addInvoiceToolStripMenuItem.Name = "addInvoiceToolStripMenuItem";
            addInvoiceToolStripMenuItem.Size = new Size(196, 38);
            addInvoiceToolStripMenuItem.Text = "إضافة فاتورة جديدة";
            addInvoiceToolStripMenuItem.Click += addInvoiceToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(193, 6);
            // 
            // frmSupplierPaymentManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1204, 852);
            Controls.Add(cbPaymentStatus);
            Controls.Add(dtpMax);
            Controls.Add(label5);
            Controls.Add(dtpMin);
            Controls.Add(label6);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(btnAddNewReciept);
            Controls.Add(label2);
            Controls.Add(dgvPaymentAllocations);
            Controls.Add(btnClose);
            Controls.Add(lblCount);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(txtFilterValue);
            Controls.Add(pictureBox1);
            Name = "frmSupplierPaymentManagement";
            Text = "frmSupplierPayments";
            Load += frmSupplierPaymentManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPaymentAllocations).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExportExcel;
        private Button btnRefresh;
        private Button btnAddNewReciept;
        private Label label2;
        private DataGridView dgvPaymentAllocations;
        private Button btnClose;
        private Label lblCount;
        private Label label3;
        private Label label1;
        private TextBox txtFilterValue;
        private PictureBox pictureBox1;
        private DateTimePicker dtpMax;
        private Label label5;
        private DateTimePicker dtpMin;
        private Label label6;
        private ComboBox cbPaymentStatus;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem addPaymentToolStripMenuItem;
        private ToolStripMenuItem deletePaymentToolStripMenuItem;
        private ToolStripMenuItem addInvoiceToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
    }
}