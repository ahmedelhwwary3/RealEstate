namespace RealEstate.Contracts
{
    partial class frmAddEditSaleContract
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
            btnSave = new Button();
            btnClose = new Button();
            lblTitle = new Label();
            errorProvider1 = new ErrorProvider(components);
            tcContract = new TabControl();
            tpPerson = new TabPage();
            btnNext = new Button();
            ctrlSearchPerson1 = new RealEstate.People.Controls.ctrlSearchPerson();
            tpContract = new TabPage();
            pnlAddInstallmentsData = new Panel();
            label9 = new Label();
            label8 = new Label();
            dtpFirstDueDate = new DateTimePicker();
            nudInstallmentIntervalMonths = new NumericUpDown();
            lblNotesTitle = new Label();
            txtNotes = new TextBox();
            gbInstallments = new GroupBox();
            lblExpectedHandoverDate = new Label();
            lblContractPaymentType = new Label();
            label12 = new Label();
            lblId = new Label();
            label11 = new Label();
            label10 = new Label();
            pnlCashContractData = new Panel();
            dtpContractDate = new DateTimePicker();
            label7 = new Label();
            cbBuildings = new ComboBox();
            txtAreaAtContract = new TextBox();
            label1 = new Label();
            label3 = new Label();
            txtDownPaymentAmount = new TextBox();
            label5 = new Label();
            txtContractAmount = new TextBox();
            cbApartments = new ComboBox();
            label2 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            tcContract.SuspendLayout();
            tpPerson.SuspendLayout();
            tpContract.SuspendLayout();
            pnlAddInstallmentsData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudInstallmentIntervalMonths).BeginInit();
            gbInstallments.SuspendLayout();
            pnlCashContractData.SuspendLayout();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.Location = new Point(839, 560);
            btnSave.Margin = new Padding(4, 3, 4, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(161, 48);
            btnSave.TabIndex = 158;
            btnSave.Text = "حفظ";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(646, 560);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 159;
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
            lblTitle.Location = new Point(388, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(295, 39);
            lblTitle.TabIndex = 161;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إضافة و تعديل عقد بيع";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // tcContract
            // 
            tcContract.Controls.Add(tpPerson);
            tcContract.Controls.Add(tpContract);
            tcContract.Location = new Point(12, 62);
            tcContract.Name = "tcContract";
            tcContract.SelectedIndex = 0;
            tcContract.Size = new Size(1062, 492);
            tcContract.TabIndex = 162;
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
            // tpContract
            // 
            tpContract.BackColor = Color.Snow;
            tpContract.Controls.Add(pnlAddInstallmentsData);
            tpContract.Controls.Add(lblNotesTitle);
            tpContract.Controls.Add(txtNotes);
            tpContract.Controls.Add(gbInstallments);
            tpContract.Controls.Add(pnlCashContractData);
            tpContract.Location = new Point(4, 24);
            tpContract.Name = "tpContract";
            tpContract.Padding = new Padding(3);
            tpContract.Size = new Size(1054, 464);
            tpContract.TabIndex = 1;
            tpContract.Text = "بيانات العقد";
            // 
            // pnlAddInstallmentsData
            // 
            pnlAddInstallmentsData.Controls.Add(label9);
            pnlAddInstallmentsData.Controls.Add(label8);
            pnlAddInstallmentsData.Controls.Add(dtpFirstDueDate);
            pnlAddInstallmentsData.Controls.Add(nudInstallmentIntervalMonths);
            pnlAddInstallmentsData.Location = new Point(556, 193);
            pnlAddInstallmentsData.Name = "pnlAddInstallmentsData";
            pnlAddInstallmentsData.Size = new Size(481, 133);
            pnlAddInstallmentsData.TabIndex = 192;
            // 
            // label9
            // 
            label9.AllowDrop = true;
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(314, 83);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(100, 20);
            label9.TabIndex = 189;
            label9.Text = "تاريخ أول قسط";
            // 
            // label8
            // 
            label8.AllowDrop = true;
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(323, 20);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(83, 20);
            label8.TabIndex = 188;
            label8.Text = "عدد االشهور";
            // 
            // dtpFirstDueDate
            // 
            dtpFirstDueDate.Location = new Point(15, 80);
            dtpFirstDueDate.Name = "dtpFirstDueDate";
            dtpFirstDueDate.Size = new Size(234, 23);
            dtpFirstDueDate.TabIndex = 185;
            dtpFirstDueDate.ValueChanged += dtpFirstDueDate_ValueChanged;
            // 
            // nudInstallmentIntervalMonths
            // 
            nudInstallmentIntervalMonths.Location = new Point(163, 17);
            nudInstallmentIntervalMonths.Name = "nudInstallmentIntervalMonths";
            nudInstallmentIntervalMonths.Size = new Size(86, 23);
            nudInstallmentIntervalMonths.TabIndex = 184;
            nudInstallmentIntervalMonths.ValueChanged += nudInstallmentIntervalMonths_ValueChanged;
            // 
            // lblNotesTitle
            // 
            lblNotesTitle.AllowDrop = true;
            lblNotesTitle.AutoSize = true;
            lblNotesTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotesTitle.Location = new Point(930, 344);
            lblNotesTitle.Margin = new Padding(4, 0, 4, 0);
            lblNotesTitle.Name = "lblNotesTitle";
            lblNotesTitle.Size = new Size(62, 20);
            lblNotesTitle.TabIndex = 193;
            lblNotesTitle.Text = "ملاحظات";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(585, 367);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(416, 82);
            txtNotes.TabIndex = 192;
            // 
            // gbInstallments
            // 
            gbInstallments.BackColor = Color.AntiqueWhite;
            gbInstallments.Controls.Add(lblExpectedHandoverDate);
            gbInstallments.Controls.Add(lblContractPaymentType);
            gbInstallments.Controls.Add(label12);
            gbInstallments.Controls.Add(lblId);
            gbInstallments.Controls.Add(label11);
            gbInstallments.Controls.Add(label10);
            gbInstallments.Location = new Point(556, 6);
            gbInstallments.Name = "gbInstallments";
            gbInstallments.Size = new Size(481, 174);
            gbInstallments.TabIndex = 191;
            gbInstallments.TabStop = false;
            gbInstallments.Text = "بيانات الأقساط";
            // 
            // lblExpectedHandoverDate
            // 
            lblExpectedHandoverDate.AllowDrop = true;
            lblExpectedHandoverDate.AutoSize = true;
            lblExpectedHandoverDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblExpectedHandoverDate.ForeColor = Color.Black;
            lblExpectedHandoverDate.Location = new Point(177, 31);
            lblExpectedHandoverDate.Margin = new Padding(4, 0, 4, 0);
            lblExpectedHandoverDate.Name = "lblExpectedHandoverDate";
            lblExpectedHandoverDate.Size = new Size(25, 20);
            lblExpectedHandoverDate.TabIndex = 203;
            lblExpectedHandoverDate.Text = "Id";
            // 
            // lblContractPaymentType
            // 
            lblContractPaymentType.AllowDrop = true;
            lblContractPaymentType.AutoSize = true;
            lblContractPaymentType.BackColor = Color.AntiqueWhite;
            lblContractPaymentType.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContractPaymentType.Location = new Point(172, 129);
            lblContractPaymentType.Margin = new Padding(4, 0, 4, 0);
            lblContractPaymentType.Name = "lblContractPaymentType";
            lblContractPaymentType.Size = new Size(34, 20);
            lblContractPaymentType.TabIndex = 202;
            lblContractPaymentType.Text = ".....";
            // 
            // label12
            // 
            label12.AllowDrop = true;
            label12.AutoSize = true;
            label12.BackColor = Color.AntiqueWhite;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(333, 130);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(65, 20);
            label12.TabIndex = 201;
            label12.Text = "نوع الدفع";
            // 
            // lblId
            // 
            lblId.AllowDrop = true;
            lblId.AutoSize = true;
            lblId.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.ForeColor = Color.Red;
            lblId.Location = new Point(177, 83);
            lblId.Margin = new Padding(4, 0, 4, 0);
            lblId.Name = "lblId";
            lblId.Size = new Size(25, 20);
            lblId.TabIndex = 196;
            lblId.Text = "Id";
            // 
            // label11
            // 
            label11.AllowDrop = true;
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(336, 83);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(58, 20);
            label11.TabIndex = 195;
            label11.Text = "العقد Id";
            // 
            // label10
            // 
            label10.AllowDrop = true;
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(279, 31);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(172, 20);
            label10.TabIndex = 190;
            label10.Text = "تاريخ القسط الأخير المتوقع";
            // 
            // pnlCashContractData
            // 
            pnlCashContractData.BackColor = Color.AntiqueWhite;
            pnlCashContractData.BorderStyle = BorderStyle.FixedSingle;
            pnlCashContractData.Controls.Add(dtpContractDate);
            pnlCashContractData.Controls.Add(label7);
            pnlCashContractData.Controls.Add(cbBuildings);
            pnlCashContractData.Controls.Add(txtAreaAtContract);
            pnlCashContractData.Controls.Add(label1);
            pnlCashContractData.Controls.Add(label3);
            pnlCashContractData.Controls.Add(txtDownPaymentAmount);
            pnlCashContractData.Controls.Add(label5);
            pnlCashContractData.Controls.Add(txtContractAmount);
            pnlCashContractData.Controls.Add(cbApartments);
            pnlCashContractData.Controls.Add(label2);
            pnlCashContractData.Controls.Add(label6);
            pnlCashContractData.Dock = DockStyle.Left;
            pnlCashContractData.Location = new Point(3, 3);
            pnlCashContractData.Name = "pnlCashContractData";
            pnlCashContractData.Size = new Size(536, 458);
            pnlCashContractData.TabIndex = 163;
            // 
            // dtpContractDate
            // 
            dtpContractDate.Location = new Point(113, 358);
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
            label7.Location = new Point(390, 359);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(76, 20);
            label7.TabIndex = 211;
            label7.Text = "تاريخ العقد";
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(61, 63);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(286, 23);
            cbBuildings.TabIndex = 197;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // txtAreaAtContract
            // 
            txtAreaAtContract.BackColor = SystemColors.Info;
            txtAreaAtContract.Location = new Point(164, 299);
            txtAreaAtContract.Name = "txtAreaAtContract";
            txtAreaAtContract.Size = new Size(183, 23);
            txtAreaAtContract.TabIndex = 209;
            txtAreaAtContract.TextAlign = HorizontalAlignment.Right;
            txtAreaAtContract.KeyPress += NumericValue_KeyPress;
            txtAreaAtContract.Validating += txtAreaAtContract_Validating;
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.BackColor = Color.AntiqueWhite;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(415, 64);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 199;
            label1.Text = "العمارة";
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.AutoSize = true;
            label3.BackColor = Color.AntiqueWhite;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(381, 300);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 208;
            label3.Text = "مساحة الشقة";
            // 
            // txtDownPaymentAmount
            // 
            txtDownPaymentAmount.BackColor = SystemColors.Info;
            txtDownPaymentAmount.Location = new Point(164, 240);
            txtDownPaymentAmount.Name = "txtDownPaymentAmount";
            txtDownPaymentAmount.Size = new Size(183, 23);
            txtDownPaymentAmount.TabIndex = 207;
            txtDownPaymentAmount.Text = "0";
            txtDownPaymentAmount.TextAlign = HorizontalAlignment.Right;
            txtDownPaymentAmount.TextChanged += txtDownPaymentAmount_TextChanged;
            txtDownPaymentAmount.KeyPress += NumericValue_KeyPress;
            txtDownPaymentAmount.Validating += txtDownPaymentAmount_Validating;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.BackColor = Color.AntiqueWhite;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(381, 182);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(85, 20);
            label5.TabIndex = 201;
            label5.Text = "إجمالي المبلغ";
            // 
            // txtContractAmount
            // 
            txtContractAmount.BackColor = SystemColors.Info;
            txtContractAmount.Location = new Point(164, 181);
            txtContractAmount.Name = "txtContractAmount";
            txtContractAmount.Size = new Size(183, 23);
            txtContractAmount.TabIndex = 206;
            txtContractAmount.Text = " ";
            txtContractAmount.TextAlign = HorizontalAlignment.Right;
            txtContractAmount.KeyPress += NumericValue_KeyPress;
            txtContractAmount.Validating += txtContractAmount_Validating;
            // 
            // cbApartments
            // 
            cbApartments.AllowDrop = true;
            cbApartments.DropDownStyle = ComboBoxStyle.DropDownList;
            cbApartments.FormattingEnabled = true;
            cbApartments.Location = new Point(61, 122);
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
            label2.Location = new Point(424, 123);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 202;
            label2.Text = "الشقة";
            // 
            // label6
            // 
            label6.AllowDrop = true;
            label6.AutoSize = true;
            label6.BackColor = Color.AntiqueWhite;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(424, 241);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(42, 20);
            label6.TabIndex = 203;
            label6.Text = "المقدم";
            // 
            // frmAddEditSaleContract
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(1086, 618);
            Controls.Add(tcContract);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmAddEditSaleContract";
            Text = "frmAddEditSaleContract";
            Load += frmAddEditSaleContract_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            tcContract.ResumeLayout(false);
            tpPerson.ResumeLayout(false);
            tpContract.ResumeLayout(false);
            tpContract.PerformLayout();
            pnlAddInstallmentsData.ResumeLayout(false);
            pnlAddInstallmentsData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudInstallmentIntervalMonths).EndInit();
            gbInstallments.ResumeLayout(false);
            gbInstallments.PerformLayout();
            pnlCashContractData.ResumeLayout(false);
            pnlCashContractData.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnSave;
        private Button btnClose;
        private Label lblTitle;
        private ErrorProvider errorProvider1;
        private TabControl tcContract;
        private TabPage tpPerson;
        private People.Controls.ctrlSearchPerson ctrlSearchPerson1;
        private Button btnNext;
        private TabPage tpContract;
        private Label lblNotesTitle;
        private TextBox txtNotes;
        private GroupBox gbInstallments;
        private Label lblId;
        private Label label11;
        private Panel pnlAddInstallmentsData;
        private Label label9;
        private Label label8;
        private DateTimePicker dtpFirstDueDate;
        private NumericUpDown nudInstallmentIntervalMonths;
        private Label label10;
        private Panel pnlCashContractData;
        private DateTimePicker dtpContractDate;
        private Label label7;
        private ComboBox cbBuildings;
        private TextBox txtAreaAtContract;
        private Label label1;
        private Label label3;
        private TextBox txtDownPaymentAmount;
        private Label label5;
        private TextBox txtContractAmount;
        private ComboBox cbApartments;
        private Label label2;
        private Label label6;
        private Label lblContractPaymentType;
        private Label label12;
        private Label lblExpectedHandoverDate;
    }
}