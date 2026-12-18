namespace RealEstate.PurchaseInvoices
{
    partial class frmAddPurchaseInvoice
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
            tcContract = new TabControl();
            tpPerson = new TabPage();
            btnNext = new Button();
            ctrlSearchPerson1 = new RealEstate.People.Controls.ctrlSearchPerson();
            tpInvoice = new TabPage();
            grbItems = new GroupBox();
            btnAddItem = new Button();
            lblCount = new Label();
            label3 = new Label();
            dgvInvoiceItems = new DataGridView();
            gbInvoiceDetails = new GroupBox();
            label13 = new Label();
            label14 = new Label();
            label11 = new Label();
            label12 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label4 = new Label();
            dtpContractDate = new DateTimePicker();
            label7 = new Label();
            btnSave = new Button();
            btnClose = new Button();
            lblTitle = new Label();
            tcContract.SuspendLayout();
            tpPerson.SuspendLayout();
            tpInvoice.SuspendLayout();
            grbItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceItems).BeginInit();
            gbInvoiceDetails.SuspendLayout();
            SuspendLayout();
            // 
            // tcContract
            // 
            tcContract.Controls.Add(tpPerson);
            tcContract.Controls.Add(tpInvoice);
            tcContract.Location = new Point(14, 62);
            tcContract.Name = "tcContract";
            tcContract.SelectedIndex = 0;
            tcContract.Size = new Size(1062, 492);
            tcContract.TabIndex = 166;
            // 
            // tpPerson
            // 
            tpPerson.BackColor = Color.Snow;
            tpPerson.Controls.Add(btnNext);
            tpPerson.Controls.Add(ctrlSearchPerson1);
            tpPerson.Location = new Point(4, 24);
            tpPerson.Name = "tpPerson";
            tpPerson.Padding = new Padding(3);
            tpPerson.Size = new Size(1054, 464);
            tpPerson.TabIndex = 0;
            tpPerson.Text = "بيانات الشخص";
            // 
            // btnNext
            // 
            btnNext.BackgroundImage = Properties.Resources.next;
            btnNext.BackgroundImageLayout = ImageLayout.None;
            btnNext.Location = new Point(953, 340);
            btnNext.Margin = new Padding(4, 3, 4, 3);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(74, 72);
            btnNext.TabIndex = 159;
            btnNext.TextAlign = ContentAlignment.MiddleRight;
            btnNext.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // ctrlSearchPerson1
            // 
            ctrlSearchPerson1.BackColor = Color.White;
            ctrlSearchPerson1.Location = new Point(24, 27);
            ctrlSearchPerson1.Name = "ctrlSearchPerson1";
            ctrlSearchPerson1.SearchEnabled = true;
            ctrlSearchPerson1.SearchText = "";
            ctrlSearchPerson1.Size = new Size(922, 405);
            ctrlSearchPerson1.TabIndex = 0;
            ctrlSearchPerson1.OnPersonFound += ctrlSearchPerson1_OnPersonFound;
            // 
            // tpInvoice
            // 
            tpInvoice.BackColor = Color.Snow;
            tpInvoice.Controls.Add(grbItems);
            tpInvoice.Controls.Add(gbInvoiceDetails);
            tpInvoice.Location = new Point(4, 24);
            tpInvoice.Name = "tpInvoice";
            tpInvoice.Padding = new Padding(3);
            tpInvoice.Size = new Size(1054, 464);
            tpInvoice.TabIndex = 1;
            tpInvoice.Text = "بيانات الفاتورة";
            // 
            // grbItems
            // 
            grbItems.Controls.Add(btnAddItem);
            grbItems.Controls.Add(lblCount);
            grbItems.Controls.Add(label3);
            grbItems.Controls.Add(dgvInvoiceItems);
            grbItems.Dock = DockStyle.Fill;
            grbItems.Location = new Point(3, 3);
            grbItems.Name = "grbItems";
            grbItems.Size = new Size(639, 458);
            grbItems.TabIndex = 192;
            grbItems.TabStop = false;
            grbItems.Text = "بيانات الإصناف";
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(458, 50);
            btnAddItem.Margin = new Padding(4, 3, 4, 3);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(161, 48);
            btnAddItem.TabIndex = 164;
            btnAddItem.Text = "إضافة صنف";
            btnAddItem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(120, 55);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 24;
            lblCount.Text = "???";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(28, 55);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 23;
            label3.Text = "الإجمالي";
            // 
            // dgvInvoiceItems
            // 
            dgvInvoiceItems.AllowUserToAddRows = false;
            dgvInvoiceItems.AllowUserToDeleteRows = false;
            dgvInvoiceItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInvoiceItems.Dock = DockStyle.Bottom;
            dgvInvoiceItems.Location = new Point(3, 104);
            dgvInvoiceItems.Margin = new Padding(4, 3, 4, 3);
            dgvInvoiceItems.Name = "dgvInvoiceItems";
            dgvInvoiceItems.ReadOnly = true;
            dgvInvoiceItems.Size = new Size(633, 351);
            dgvInvoiceItems.TabIndex = 22;
            // 
            // gbInvoiceDetails
            // 
            gbInvoiceDetails.BackColor = Color.AntiqueWhite;
            gbInvoiceDetails.Controls.Add(label13);
            gbInvoiceDetails.Controls.Add(label14);
            gbInvoiceDetails.Controls.Add(label11);
            gbInvoiceDetails.Controls.Add(label12);
            gbInvoiceDetails.Controls.Add(label8);
            gbInvoiceDetails.Controls.Add(label9);
            gbInvoiceDetails.Controls.Add(label10);
            gbInvoiceDetails.Controls.Add(label4);
            gbInvoiceDetails.Controls.Add(dtpContractDate);
            gbInvoiceDetails.Controls.Add(label7);
            gbInvoiceDetails.Dock = DockStyle.Right;
            gbInvoiceDetails.Location = new Point(642, 3);
            gbInvoiceDetails.Name = "gbInvoiceDetails";
            gbInvoiceDetails.Size = new Size(409, 458);
            gbInvoiceDetails.TabIndex = 191;
            gbInvoiceDetails.TabStop = false;
            gbInvoiceDetails.Text = "بيانات الفاتورة";
            // 
            // label13
            // 
            label13.AllowDrop = true;
            label13.AutoSize = true;
            label13.BackColor = Color.AntiqueWhite;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Red;
            label13.Location = new Point(105, 361);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(49, 20);
            label13.TabIndex = 219;
            label13.Text = "1000";
            // 
            // label14
            // 
            label14.AllowDrop = true;
            label14.AutoSize = true;
            label14.BackColor = Color.AntiqueWhite;
            label14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(281, 361);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(104, 20);
            label14.TabIndex = 218;
            label14.Text = "الإجمالي النهائي";
            // 
            // label11
            // 
            label11.AllowDrop = true;
            label11.AutoSize = true;
            label11.BackColor = Color.AntiqueWhite;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(105, 284);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(49, 20);
            label11.TabIndex = 217;
            label11.Text = "1000";
            // 
            // label12
            // 
            label12.AllowDrop = true;
            label12.AutoSize = true;
            label12.BackColor = Color.AntiqueWhite;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(274, 284);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(111, 20);
            label12.TabIndex = 216;
            label12.Text = "مصاريف إضافية";
            // 
            // label8
            // 
            label8.AllowDrop = true;
            label8.AutoSize = true;
            label8.BackColor = Color.AntiqueWhite;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(105, 207);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 215;
            label8.Text = "1000";
            // 
            // label9
            // 
            label9.AllowDrop = true;
            label9.AutoSize = true;
            label9.BackColor = Color.AntiqueWhite;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(337, 207);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(48, 20);
            label9.TabIndex = 214;
            label9.Text = "الخصم";
            // 
            // label10
            // 
            label10.AllowDrop = true;
            label10.AutoSize = true;
            label10.BackColor = Color.AntiqueWhite;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(105, 130);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(49, 20);
            label10.TabIndex = 213;
            label10.Text = "1000";
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.BackColor = Color.AntiqueWhite;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(284, 130);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(101, 20);
            label4.TabIndex = 212;
            label4.Text = "إجمالي الفاتورة";
            // 
            // dtpContractDate
            // 
            dtpContractDate.Location = new Point(12, 52);
            dtpContractDate.Name = "dtpContractDate";
            dtpContractDate.Size = new Size(234, 23);
            dtpContractDate.TabIndex = 210;
            // 
            // label7
            // 
            label7.AllowDrop = true;
            label7.AutoSize = true;
            label7.BackColor = Color.AntiqueWhite;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(289, 53);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(96, 20);
            label7.TabIndex = 211;
            label7.Text = "تاريخ الفاتورة";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(841, 560);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 163;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(648, 560);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 164;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.White;
            lblTitle.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(409, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(251, 39);
            lblTitle.TabIndex = 165;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إضافة فاتورة شراء";
            // 
            // frmAddPurchaseInvoice
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 618);
            Controls.Add(tcContract);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmAddPurchaseInvoice";
            Text = "frmAddEditPurchaseInvoice";
            Load += frmAddEditPurchaseInvoice_Load;
            tcContract.ResumeLayout(false);
            tpPerson.ResumeLayout(false);
            tpInvoice.ResumeLayout(false);
            grbItems.ResumeLayout(false);
            grbItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceItems).EndInit();
            gbInvoiceDetails.ResumeLayout(false);
            gbInvoiceDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tcContract;
        private TabPage tpPerson;
        private Button btnNext;
        private People.Controls.ctrlSearchPerson ctrlSearchPerson1;
        private TabPage tpInvoice;
        private GroupBox gbInvoiceDetails;
        private DateTimePicker dtpContractDate;
        private Label label7;
        private Button btnSave;
        private Button btnClose;
        private Label lblTitle;
        private Label label13;
        private Label label14;
        private Label label11;
        private Label label12;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label4;
        private GroupBox grbItems;
        private DataGridView dgvInvoiceItems;
        private Button btnAddItem;
        private Label lblCount;
        private Label label3;
    }
}