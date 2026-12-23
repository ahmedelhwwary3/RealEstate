namespace RealEstate.SupplierPayments
{
    partial class frmAddSupplierPayment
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
            tcContract = new TabControl();
            tpPerson = new TabPage();
            btnNext = new Button();
            ctrlSearchPerson1 = new RealEstate.People.Controls.ctrlSearchPerson();
            tpPayment = new TabPage();
            lblNotesTitle = new Label();
            txtNotes = new TextBox();
            gbInstallments = new GroupBox();
            lblRemainingAmount = new Label();
            label8 = new Label();
            label11 = new Label();
            lblPaymentId = new Label();
            pnlPaymentData = new Panel();
            dtpPaymentDate = new DateTimePicker();
            txtPaymentAmount = new TextBox();
            label7 = new Label();
            label5 = new Label();
            cbInvoices = new ComboBox();
            label2 = new Label();
            btnSave = new Button();
            btnClose = new Button();
            lblTitle = new Label();
            errorProvider1 = new ErrorProvider(components);
            tcContract.SuspendLayout();
            tpPerson.SuspendLayout();
            tpPayment.SuspendLayout();
            gbInstallments.SuspendLayout();
            pnlPaymentData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // tcContract
            // 
            tcContract.Controls.Add(tpPerson);
            tcContract.Controls.Add(tpPayment);
            tcContract.Location = new Point(11, 61);
            tcContract.Name = "tcContract";
            tcContract.SelectedIndex = 0;
            tcContract.Size = new Size(1062, 492);
            tcContract.TabIndex = 170;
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
            // tpPayment
            // 
            tpPayment.BackColor = Color.Snow;
            tpPayment.Controls.Add(lblNotesTitle);
            tpPayment.Controls.Add(txtNotes);
            tpPayment.Controls.Add(gbInstallments);
            tpPayment.Controls.Add(pnlPaymentData);
            tpPayment.Location = new Point(4, 24);
            tpPayment.Name = "tpPayment";
            tpPayment.Padding = new Padding(3);
            tpPayment.Size = new Size(1054, 464);
            tpPayment.TabIndex = 1;
            tpPayment.Text = "بيانات الدفع";
            // 
            // lblNotesTitle
            // 
            lblNotesTitle.AllowDrop = true;
            lblNotesTitle.AutoSize = true;
            lblNotesTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotesTitle.Location = new Point(940, 329);
            lblNotesTitle.Margin = new Padding(4, 0, 4, 0);
            lblNotesTitle.Name = "lblNotesTitle";
            lblNotesTitle.Size = new Size(62, 20);
            lblNotesTitle.TabIndex = 195;
            lblNotesTitle.Text = "ملاحظات";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(592, 349);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(416, 82);
            txtNotes.TabIndex = 194;
            // 
            // gbInstallments
            // 
            gbInstallments.BackColor = Color.AntiqueWhite;
            gbInstallments.Controls.Add(lblRemainingAmount);
            gbInstallments.Controls.Add(label8);
            gbInstallments.Controls.Add(label11);
            gbInstallments.Controls.Add(lblPaymentId);
            gbInstallments.Location = new Point(556, 6);
            gbInstallments.Name = "gbInstallments";
            gbInstallments.Size = new Size(481, 169);
            gbInstallments.TabIndex = 191;
            gbInstallments.TabStop = false;
            gbInstallments.Text = "بيانات أخرى";
            // 
            // lblRemainingAmount
            // 
            lblRemainingAmount.AllowDrop = true;
            lblRemainingAmount.AutoSize = true;
            lblRemainingAmount.BackColor = Color.AntiqueWhite;
            lblRemainingAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemainingAmount.Location = new Point(130, 43);
            lblRemainingAmount.Margin = new Padding(4, 0, 4, 0);
            lblRemainingAmount.Name = "lblRemainingAmount";
            lblRemainingAmount.Size = new Size(29, 20);
            lblRemainingAmount.TabIndex = 214;
            lblRemainingAmount.Text = "....";
            // 
            // label8
            // 
            label8.AllowDrop = true;
            label8.AutoSize = true;
            label8.BackColor = Color.AntiqueWhite;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(319, 43);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 213;
            label8.Text = "المتبقي";
            // 
            // label11
            // 
            label11.AllowDrop = true;
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(312, 102);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(65, 20);
            label11.TabIndex = 195;
            label11.Text = "الدفعة Id";
            // 
            // lblPaymentId
            // 
            lblPaymentId.AllowDrop = true;
            lblPaymentId.AutoSize = true;
            lblPaymentId.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentId.ForeColor = Color.Red;
            lblPaymentId.Location = new Point(132, 102);
            lblPaymentId.Margin = new Padding(4, 0, 4, 0);
            lblPaymentId.Name = "lblPaymentId";
            lblPaymentId.Size = new Size(25, 20);
            lblPaymentId.TabIndex = 196;
            lblPaymentId.Text = "Id";
            // 
            // pnlPaymentData
            // 
            pnlPaymentData.BackColor = Color.AntiqueWhite;
            pnlPaymentData.BorderStyle = BorderStyle.FixedSingle;
            pnlPaymentData.Controls.Add(dtpPaymentDate);
            pnlPaymentData.Controls.Add(txtPaymentAmount);
            pnlPaymentData.Controls.Add(label7);
            pnlPaymentData.Controls.Add(label5);
            pnlPaymentData.Controls.Add(cbInvoices);
            pnlPaymentData.Controls.Add(label2);
            pnlPaymentData.Dock = DockStyle.Left;
            pnlPaymentData.Location = new Point(3, 3);
            pnlPaymentData.Name = "pnlPaymentData";
            pnlPaymentData.Size = new Size(536, 458);
            pnlPaymentData.TabIndex = 163;
            // 
            // dtpPaymentDate
            // 
            dtpPaymentDate.Location = new Point(105, 294);
            dtpPaymentDate.Name = "dtpPaymentDate";
            dtpPaymentDate.Size = new Size(234, 23);
            dtpPaymentDate.TabIndex = 213;
            // 
            // txtPaymentAmount
            // 
            txtPaymentAmount.BackColor = SystemColors.Info;
            txtPaymentAmount.Location = new Point(156, 207);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new Size(183, 23);
            txtPaymentAmount.TabIndex = 212;
            txtPaymentAmount.TextChanged += txtPaymentAmount_TextChanged;
            txtPaymentAmount.Validating += txtPaymentAmount_Validating;
            // 
            // label7
            // 
            label7.AllowDrop = true;
            label7.AutoSize = true;
            label7.BackColor = Color.AntiqueWhite;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(381, 295);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(97, 20);
            label7.TabIndex = 211;
            label7.Text = "تاريخ الإيصال";
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.BackColor = Color.AntiqueWhite;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(387, 208);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(85, 20);
            label5.TabIndex = 201;
            label5.Text = "إجمالي المبلغ";
            // 
            // cbInvoices
            // 
            cbInvoices.AllowDrop = true;
            cbInvoices.DropDownStyle = ComboBoxStyle.DropDownList;
            cbInvoices.FormattingEnabled = true;
            cbInvoices.Location = new Point(53, 120);
            cbInvoices.Margin = new Padding(4, 3, 4, 3);
            cbInvoices.Name = "cbInvoices";
            cbInvoices.Size = new Size(286, 23);
            cbInvoices.TabIndex = 198;
            cbInvoices.SelectedIndexChanged += cbInvoices_SelectedIndexChanged;
            cbInvoices.Validating += cbInvoiceNumber_Validating;
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.AutoSize = true;
            label2.BackColor = Color.AntiqueWhite;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(401, 121);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 202;
            label2.Text = "الفاتورة";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(838, 559);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 167;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(645, 559);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 168;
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
            lblTitle.Location = new Point(412, 19);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(314, 39);
            lblTitle.TabIndex = 169;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إضافة دفعة فاتورة شراء";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmAddSupplierPayment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 618);
            Controls.Add(tcContract);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmAddSupplierPayment";
            Text = "frmAddSupplierPayment";
            Load += frmAddSupplierPayment_Load;
            tcContract.ResumeLayout(false);
            tpPerson.ResumeLayout(false);
            tpPayment.ResumeLayout(false);
            tpPayment.PerformLayout();
            gbInstallments.ResumeLayout(false);
            gbInstallments.PerformLayout();
            pnlPaymentData.ResumeLayout(false);
            pnlPaymentData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tcContract;
        private TabPage tpPerson;
        private Button btnNext;
        private People.Controls.ctrlSearchPerson ctrlSearchPerson1;
        private TabPage tpPayment;
        private Label lblNotesTitle;
        private TextBox txtNotes;
        private GroupBox gbInstallments;
        private Label label3; 
        private Label lblRemainingAmount;
        private Label label4;
        private Label label8;
        private Label label11; 
        private Label lblPaymentId;
        private Panel pnlPaymentData;
        private DateTimePicker dtpPaymentDate;
        private Label label7;
        private Label label5;
        private TextBox txtPaymentAmount;
        private Button btnSave;
        private Button btnClose;
        private Label lblTitle;
        private ErrorProvider errorProvider1; 
        private Label label1;
        private ComboBox cbInvoices;
        private Label label2;
    }
}