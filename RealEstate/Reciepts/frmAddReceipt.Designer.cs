namespace RealEstate.Reciepts
{
    partial class frmAddReceipt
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
            tpReceipt = new TabPage();
            lblNotesTitle = new Label();
            txtNotes = new TextBox();
            gbInstallments = new GroupBox();
            label3 = new Label();
            lblReceiptNumber = new Label();
            lblRemainingAmount = new Label();
            label4 = new Label();
            label8 = new Label();
            label11 = new Label();
            lblReceiptAllocationType = new Label();
            lblReceiptId = new Label();
            pnlCashContractData = new Panel();
            dtpReceiptDate = new DateTimePicker();
            label7 = new Label();
            cbBuildings = new ComboBox();
            label1 = new Label();
            label5 = new Label();
            txtReceiptAmount = new TextBox();
            cbApartments = new ComboBox();
            label2 = new Label();
            btnSave = new Button();
            btnClose = new Button();
            lblTitle = new Label();
            errorProvider1 = new ErrorProvider(components);
            tcContract.SuspendLayout();
            tpPerson.SuspendLayout();
            tpReceipt.SuspendLayout();
            gbInstallments.SuspendLayout();
            pnlCashContractData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // tcContract
            // 
            tcContract.Controls.Add(tpPerson);
            tcContract.Controls.Add(tpReceipt);
            tcContract.Location = new Point(12, 64);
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
            // tpReceipt
            // 
            tpReceipt.BackColor = Color.Snow;
            tpReceipt.Controls.Add(lblNotesTitle);
            tpReceipt.Controls.Add(txtNotes);
            tpReceipt.Controls.Add(gbInstallments);
            tpReceipt.Controls.Add(pnlCashContractData);
            tpReceipt.Location = new Point(4, 24);
            tpReceipt.Name = "tpReceipt";
            tpReceipt.Padding = new Padding(3);
            tpReceipt.Size = new Size(1054, 464);
            tpReceipt.TabIndex = 1;
            tpReceipt.Text = "بيانات الإيصال";
            // 
            // lblNotesTitle
            // 
            lblNotesTitle.AllowDrop = true;
            lblNotesTitle.AutoSize = true;
            lblNotesTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotesTitle.Location = new Point(937, 326);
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
            gbInstallments.Controls.Add(label3);
            gbInstallments.Controls.Add(lblReceiptNumber);
            gbInstallments.Controls.Add(lblRemainingAmount);
            gbInstallments.Controls.Add(label4);
            gbInstallments.Controls.Add(label8);
            gbInstallments.Controls.Add(label11);
            gbInstallments.Controls.Add(lblReceiptAllocationType);
            gbInstallments.Controls.Add(lblReceiptId);
            gbInstallments.Location = new Point(556, 6);
            gbInstallments.Name = "gbInstallments";
            gbInstallments.Size = new Size(481, 255);
            gbInstallments.TabIndex = 191;
            gbInstallments.TabStop = false;
            gbInstallments.Text = "بيانات أخرى";
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(307, 208);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 215;
            label3.Text = "رقم الإيصال";
            // 
            // lblReceiptNumber
            // 
            lblReceiptNumber.AllowDrop = true;
            lblReceiptNumber.AutoSize = true;
            lblReceiptNumber.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReceiptNumber.ForeColor = Color.Red;
            lblReceiptNumber.Location = new Point(134, 208);
            lblReceiptNumber.Margin = new Padding(4, 0, 4, 0);
            lblReceiptNumber.Name = "lblReceiptNumber";
            lblReceiptNumber.Size = new Size(25, 20);
            lblReceiptNumber.TabIndex = 216;
            lblReceiptNumber.Text = "Id";
            // 
            // lblRemainingAmount
            // 
            lblRemainingAmount.AllowDrop = true;
            lblRemainingAmount.AutoSize = true;
            lblRemainingAmount.BackColor = Color.AntiqueWhite;
            lblRemainingAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemainingAmount.Location = new Point(132, 90);
            lblRemainingAmount.Margin = new Padding(4, 0, 4, 0);
            lblRemainingAmount.Name = "lblRemainingAmount";
            lblRemainingAmount.Size = new Size(29, 20);
            lblRemainingAmount.TabIndex = 214;
            lblRemainingAmount.Text = "....";
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.BackColor = Color.AntiqueWhite;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(314, 31);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 200;
            label4.Text = "نوع الدفع";
            // 
            // label8
            // 
            label8.AllowDrop = true;
            label8.AutoSize = true;
            label8.BackColor = Color.AntiqueWhite;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(321, 90);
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
            label11.Location = new Point(307, 149);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(79, 20);
            label11.TabIndex = 195;
            label11.Text = "الإيصال Id";
            // 
            // lblReceiptAllocationType
            // 
            lblReceiptAllocationType.AllowDrop = true;
            lblReceiptAllocationType.AutoSize = true;
            lblReceiptAllocationType.BackColor = Color.AntiqueWhite;
            lblReceiptAllocationType.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReceiptAllocationType.Location = new Point(132, 31);
            lblReceiptAllocationType.Margin = new Padding(4, 0, 4, 0);
            lblReceiptAllocationType.Name = "lblReceiptAllocationType";
            lblReceiptAllocationType.Size = new Size(29, 20);
            lblReceiptAllocationType.TabIndex = 212;
            lblReceiptAllocationType.Text = "....";
            // 
            // lblReceiptId
            // 
            lblReceiptId.AllowDrop = true;
            lblReceiptId.AutoSize = true;
            lblReceiptId.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReceiptId.ForeColor = Color.Red;
            lblReceiptId.Location = new Point(134, 149);
            lblReceiptId.Margin = new Padding(4, 0, 4, 0);
            lblReceiptId.Name = "lblReceiptId";
            lblReceiptId.Size = new Size(25, 20);
            lblReceiptId.TabIndex = 196;
            lblReceiptId.Text = "Id";
            // 
            // pnlCashContractData
            // 
            pnlCashContractData.BackColor = Color.AntiqueWhite;
            pnlCashContractData.BorderStyle = BorderStyle.FixedSingle;
            pnlCashContractData.Controls.Add(dtpReceiptDate);
            pnlCashContractData.Controls.Add(label7);
            pnlCashContractData.Controls.Add(cbBuildings);
            pnlCashContractData.Controls.Add(label1);
            pnlCashContractData.Controls.Add(label5);
            pnlCashContractData.Controls.Add(txtReceiptAmount);
            pnlCashContractData.Controls.Add(cbApartments);
            pnlCashContractData.Controls.Add(label2);
            pnlCashContractData.Dock = DockStyle.Left;
            pnlCashContractData.Location = new Point(3, 3);
            pnlCashContractData.Name = "pnlCashContractData";
            pnlCashContractData.Size = new Size(536, 458);
            pnlCashContractData.TabIndex = 163;
            // 
            // dtpReceiptDate
            // 
            dtpReceiptDate.Location = new Point(116, 342);
            dtpReceiptDate.Name = "dtpReceiptDate";
            dtpReceiptDate.Size = new Size(234, 23);
            dtpReceiptDate.TabIndex = 210;
            // 
            // label7
            // 
            label7.AllowDrop = true;
            label7.AutoSize = true;
            label7.BackColor = Color.AntiqueWhite;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(392, 343);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(97, 20);
            label7.TabIndex = 211;
            label7.Text = "تاريخ الإيصال";
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(64, 81);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(286, 23);
            cbBuildings.TabIndex = 197;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.BackColor = Color.AntiqueWhite;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(415, 82);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 199;
            label1.Text = "العمارة";
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.BackColor = Color.AntiqueWhite;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(398, 256);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(85, 20);
            label5.TabIndex = 201;
            label5.Text = "إجمالي المبلغ";
            // 
            // txtReceiptAmount
            // 
            txtReceiptAmount.BackColor = SystemColors.Info;
            txtReceiptAmount.Location = new Point(167, 255);
            txtReceiptAmount.Name = "txtReceiptAmount";
            txtReceiptAmount.Size = new Size(183, 23);
            txtReceiptAmount.TabIndex = 206;
            txtReceiptAmount.KeyPress += txtReceiptAmount_KeyPress;
            txtReceiptAmount.Validating += txtReceiptAmount_Validating;
            // 
            // cbApartments
            // 
            cbApartments.AllowDrop = true;
            cbApartments.DropDownStyle = ComboBoxStyle.DropDownList;
            cbApartments.FormattingEnabled = true;
            cbApartments.Location = new Point(64, 168);
            cbApartments.Margin = new Padding(4, 3, 4, 3);
            cbApartments.Name = "cbApartments";
            cbApartments.Size = new Size(286, 23);
            cbApartments.TabIndex = 198;
            cbApartments.SelectedIndexChanged += cbApartments_SelectedIndexChanged;
            cbApartments.Validating += cbApartments_Validating;
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.AutoSize = true;
            label2.BackColor = Color.AntiqueWhite;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(419, 169);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 202;
            label2.Text = "الشقة";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(839, 562);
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
            btnClose.Location = new Point(646, 562);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 164;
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
            lblTitle.Location = new Point(413, 22);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(279, 39);
            lblTitle.TabIndex = 165;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إضافة إيصال تحصيل";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmAddReceipt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1086, 618);
            Controls.Add(tcContract);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmAddReceipt";
            Text = "frmAddEditReciept";
            Load += frmAddReceipt_Load;
            tcContract.ResumeLayout(false);
            tpPerson.ResumeLayout(false);
            tpReceipt.ResumeLayout(false);
            tpReceipt.PerformLayout();
            gbInstallments.ResumeLayout(false);
            gbInstallments.PerformLayout();
            pnlCashContractData.ResumeLayout(false);
            pnlCashContractData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tcContract;
        private TabPage tpPerson;
        private Button btnNext;
        private People.Controls.ctrlSearchPerson ctrlSearchPerson1;
        private TabPage tpReceipt;
        private Label lblReceiptId;
        private Label label11;
        private Panel pnlCashContractData;
        private DateTimePicker dtpReceiptDate;
        private Label label7;
        private ComboBox cbBuildings;
        private Label label1;
        private Label label4;
        private Label label5;
        private TextBox txtReceiptAmount;
        private ComboBox cbApartments;
        private Label label2;
        private Button btnSave;
        private Button btnClose;
        private Label lblTitle;
        private GroupBox gbInstallments;
        private Label lblRemainingAmount;
        private Label label8;
        private Label lblReceiptAllocationType;
        private ErrorProvider errorProvider1;
        private Label label3;
        private Label lblReceiptNumber;
        private Label lblNotesTitle;
        private TextBox txtNotes;
    }
}