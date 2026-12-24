namespace RealEstate.PurchaseInvoices
{
    partial class frmPurchaseInvoiceDetails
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblNotes = new Label();
            llPersonDetails = new LinkLabel();
            llAddPayment = new LinkLabel();
            panel1 = new Panel();
            lblPaidAmount = new Label();
            label11 = new Label();
            lblDiscountAmount = new Label();
            lblAdditionalCosts = new Label();
            lblTotalDueAmount = new Label();
            lblInvoiceDate = new Label();
            lblFinalTotalAmount = new Label();
            label14 = new Label();
            label1 = new Label();
            label9 = new Label();
            label2 = new Label();
            label5 = new Label();
            btnClose = new Button();
            lblTitle = new Label();
            dgvInvoiceItems = new DataGridView();
            lblCount = new Label();
            label8 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceItems).BeginInit();
            SuspendLayout();
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotes.ForeColor = Color.Red;
            lblNotes.Location = new Point(23, 611);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(70, 20);
            lblNotes.TabIndex = 258;
            lblNotes.Text = "اسم المبنى";
            // 
            // llPersonDetails
            // 
            llPersonDetails.AutoSize = true;
            llPersonDetails.Font = new Font("Microsoft Sans Serif", 12F);
            llPersonDetails.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llPersonDetails.Location = new Point(599, 76);
            llPersonDetails.Margin = new Padding(4, 0, 4, 0);
            llPersonDetails.Name = "llPersonDetails";
            llPersonDetails.Size = new Size(76, 20);
            llPersonDetails.TabIndex = 264;
            llPersonDetails.TabStop = true;
            llPersonDetails.Text = "بيانات المورد";
            llPersonDetails.LinkClicked += llPersonDetails_LinkClicked;
            // 
            // llAddPayment
            // 
            llAddPayment.AutoSize = true;
            llAddPayment.Font = new Font("Microsoft Sans Serif", 12F);
            llAddPayment.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llAddPayment.Location = new Point(704, 76);
            llAddPayment.Margin = new Padding(4, 0, 4, 0);
            llAddPayment.Name = "llAddPayment";
            llAddPayment.Size = new Size(68, 20);
            llAddPayment.TabIndex = 263;
            llAddPayment.TabStop = true;
            llAddPayment.Text = "إضافة دفعة";
            llAddPayment.LinkClicked += llAddPayment_LinkClicked;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblPaidAmount);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(lblDiscountAmount);
            panel1.Controls.Add(lblAdditionalCosts);
            panel1.Controls.Add(lblTotalDueAmount);
            panel1.Controls.Add(lblInvoiceDate);
            panel1.Controls.Add(lblFinalTotalAmount);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(22, 99);
            panel1.Name = "panel1";
            panel1.Size = new Size(749, 137);
            panel1.TabIndex = 261;
            // 
            // lblPaidAmount
            // 
            lblPaidAmount.AllowDrop = true;
            lblPaidAmount.AutoSize = true;
            lblPaidAmount.BackColor = Color.WhiteSmoke;
            lblPaidAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaidAmount.ForeColor = Color.Red;
            lblPaidAmount.Location = new Point(39, 81);
            lblPaidAmount.Margin = new Padding(4, 0, 4, 0);
            lblPaidAmount.Name = "lblPaidAmount";
            lblPaidAmount.Size = new Size(19, 20);
            lblPaidAmount.TabIndex = 235;
            lblPaidAmount.Text = "0";
            // 
            // label11
            // 
            label11.AllowDrop = true;
            label11.AutoSize = true;
            label11.BackColor = Color.WhiteSmoke;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(112, 81);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(97, 20);
            label11.TabIndex = 234;
            label11.Text = "إجمالي المدفوع";
            // 
            // lblDiscountAmount
            // 
            lblDiscountAmount.AllowDrop = true;
            lblDiscountAmount.AutoSize = true;
            lblDiscountAmount.BackColor = Color.WhiteSmoke;
            lblDiscountAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiscountAmount.Location = new Point(278, 81);
            lblDiscountAmount.Margin = new Padding(4, 0, 4, 0);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Size = new Size(19, 20);
            lblDiscountAmount.TabIndex = 233;
            lblDiscountAmount.Text = "0";
            // 
            // lblAdditionalCosts
            // 
            lblAdditionalCosts.AllowDrop = true;
            lblAdditionalCosts.AutoSize = true;
            lblAdditionalCosts.BackColor = Color.WhiteSmoke;
            lblAdditionalCosts.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdditionalCosts.Location = new Point(278, 24);
            lblAdditionalCosts.Margin = new Padding(4, 0, 4, 0);
            lblAdditionalCosts.Name = "lblAdditionalCosts";
            lblAdditionalCosts.Size = new Size(19, 20);
            lblAdditionalCosts.TabIndex = 232;
            lblAdditionalCosts.Text = "0";
            // 
            // lblTotalDueAmount
            // 
            lblTotalDueAmount.AllowDrop = true;
            lblTotalDueAmount.AutoSize = true;
            lblTotalDueAmount.BackColor = Color.WhiteSmoke;
            lblTotalDueAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalDueAmount.Location = new Point(512, 81);
            lblTotalDueAmount.Margin = new Padding(4, 0, 4, 0);
            lblTotalDueAmount.Name = "lblTotalDueAmount";
            lblTotalDueAmount.Size = new Size(19, 20);
            lblTotalDueAmount.TabIndex = 231;
            lblTotalDueAmount.Text = "0";
            // 
            // lblInvoiceDate
            // 
            lblInvoiceDate.AllowDrop = true;
            lblInvoiceDate.AutoSize = true;
            lblInvoiceDate.BackColor = Color.WhiteSmoke;
            lblInvoiceDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInvoiceDate.Location = new Point(512, 24);
            lblInvoiceDate.Margin = new Padding(4, 0, 4, 0);
            lblInvoiceDate.Name = "lblInvoiceDate";
            lblInvoiceDate.Size = new Size(19, 20);
            lblInvoiceDate.TabIndex = 230;
            lblInvoiceDate.Text = "0";
            // 
            // lblFinalTotalAmount
            // 
            lblFinalTotalAmount.AllowDrop = true;
            lblFinalTotalAmount.AutoSize = true;
            lblFinalTotalAmount.BackColor = Color.AntiqueWhite;
            lblFinalTotalAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFinalTotalAmount.ForeColor = Color.Red;
            lblFinalTotalAmount.Location = new Point(39, 24);
            lblFinalTotalAmount.Margin = new Padding(4, 0, 4, 0);
            lblFinalTotalAmount.Name = "lblFinalTotalAmount";
            lblFinalTotalAmount.Size = new Size(19, 20);
            lblFinalTotalAmount.TabIndex = 229;
            lblFinalTotalAmount.Text = "0";
            // 
            // label14
            // 
            label14.AllowDrop = true;
            label14.AutoSize = true;
            label14.BackColor = Color.WhiteSmoke;
            label14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(108, 24);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(104, 20);
            label14.TabIndex = 228;
            label14.Text = "الإجمالي النهائي";
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.BackColor = Color.WhiteSmoke;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(355, 24);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 227;
            label1.Text = "مصاريف إضافية";
            // 
            // label9
            // 
            label9.AllowDrop = true;
            label9.AutoSize = true;
            label9.BackColor = Color.WhiteSmoke;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(355, 81);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(48, 20);
            label9.TabIndex = 226;
            label9.Text = "الخصم";
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.AutoSize = true;
            label2.BackColor = Color.WhiteSmoke;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(624, 81);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(101, 20);
            label2.TabIndex = 224;
            label2.Text = "إجمالي الفاتورة";
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.BackColor = Color.WhiteSmoke;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(624, 24);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(96, 20);
            label5.TabIndex = 223;
            label5.Text = "تاريخ الفاتورة";
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(576, 598);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 260;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(259, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(285, 39);
            lblTitle.TabIndex = 259;
            lblTitle.Tag = "";
            lblTitle.Text = "تفاصيل فاتورة الشراء";
            // 
            // dgvInvoiceItems
            // 
            dgvInvoiceItems.AllowUserToAddRows = false;
            dgvInvoiceItems.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvInvoiceItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvInvoiceItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvInvoiceItems.DefaultCellStyle = dataGridViewCellStyle2;
            dgvInvoiceItems.Location = new Point(23, 258);
            dgvInvoiceItems.Margin = new Padding(4, 3, 4, 3);
            dgvInvoiceItems.Name = "dgvInvoiceItems";
            dgvInvoiceItems.ReadOnly = true;
            dgvInvoiceItems.Size = new Size(749, 332);
            dgvInvoiceItems.TabIndex = 266;
            dgvInvoiceItems.CellFormatting += dgvInvoiceItems_CellFormatting;
            dgvInvoiceItems.DataBindingComplete += dgvInvoiceItems_DataBindingComplete;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(508, 611);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 268;
            lblCount.Text = "???";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(416, 611);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(58, 20);
            label8.TabIndex = 267;
            label8.Text = "الإجمالي";
            // 
            // frmPurchaseInvoiceDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(799, 656);
            Controls.Add(lblCount);
            Controls.Add(label8);
            Controls.Add(dgvInvoiceItems);
            Controls.Add(lblNotes);
            Controls.Add(llPersonDetails);
            Controls.Add(llAddPayment);
            Controls.Add(panel1);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmPurchaseInvoiceDetails";
            Text = "frmPurchaseInvoiceDetails";
            Load += frmPurchaseInvoiceDetails_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblNotes;
        private LinkLabel llPersonDetails;
        private LinkLabel llAddPayment;
        private Panel panel1;
        private Button btnClose;
        private Label lblTitle;
        private DataGridView dgvInvoiceItems;
        private Label lblDiscountAmount;
        private Label lblAdditionalCosts;
        private Label lblTotalDueAmount;
        private Label lblInvoiceDate;
        private Label lblFinalTotalAmount;
        private Label label14;
        private Label label1;
        private Label label9;
        private Label label2;
        private Label label5;
        private Label lblCount;
        private Label label8;
        private Label lblPaidAmount;
        private Label label11;
    }
}