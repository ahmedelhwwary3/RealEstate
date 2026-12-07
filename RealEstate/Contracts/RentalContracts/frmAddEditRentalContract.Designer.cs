namespace RealEstate.Contracts
{
    partial class frmAddEditRentalContract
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
            tpContract = new TabPage();
            chkActions = new CheckBox();
            gbActions = new GroupBox();
            label15 = new Label();
            dtpFirstDueDate = new DateTimePicker();
            label13 = new Label();
            txtDepositRefundedAmount = new TextBox();
            lblDepositSettlement = new Label();
            label14 = new Label();
            dtpDepositSettlement = new DateTimePicker();
            rbDepositSettlement = new RadioButton();
            rbTerminate = new RadioButton();
            rbReturn = new RadioButton();
            rbDeliver = new RadioButton();
            lblActualTerminationDate = new Label();
            lblReturnDate = new Label();
            lblDeliveryDate = new Label();
            label12 = new Label();
            dtpActualTerminationDate = new DateTimePicker();
            label9 = new Label();
            dtpReturnDate = new DateTimePicker();
            label3 = new Label();
            dtpDeliveryDate = new DateTimePicker();
            pnlNonEditableData = new Panel();
            lblEndDate = new Label();
            lblContractId = new Label();
            label10 = new Label();
            label11 = new Label();
            lblNotesTitle = new Label();
            txtContractNotes = new TextBox();
            pnlCashContractData = new Panel();
            label8 = new Label();
            dtpContractDate = new DateTimePicker();
            nudMonthsCount = new NumericUpDown();
            label4 = new Label();
            dtpStartDate = new DateTimePicker();
            cbBuildings = new ComboBox();
            label7 = new Label();
            label1 = new Label();
            txtSecurityDeposit = new TextBox();
            label5 = new Label();
            txtRentAmount = new TextBox();
            cbApartments = new ComboBox();
            label2 = new Label();
            label6 = new Label();
            btnSave = new Button();
            btnClose = new Button();
            lblTitle = new Label();
            errorProvider1 = new ErrorProvider(components);
            tcContract.SuspendLayout();
            tpPerson.SuspendLayout();
            tpContract.SuspendLayout();
            gbActions.SuspendLayout();
            pnlNonEditableData.SuspendLayout();
            pnlCashContractData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMonthsCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // tcContract
            // 
            tcContract.Controls.Add(tpPerson);
            tcContract.Controls.Add(tpContract);
            tcContract.Location = new Point(13, 58);
            tcContract.Name = "tcContract";
            tcContract.SelectedIndex = 0;
            tcContract.Size = new Size(1062, 503);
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
            tpPerson.Size = new Size(1054, 475);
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
            tpContract.Controls.Add(chkActions);
            tpContract.Controls.Add(gbActions);
            tpContract.Controls.Add(pnlNonEditableData);
            tpContract.Controls.Add(lblNotesTitle);
            tpContract.Controls.Add(txtContractNotes);
            tpContract.Controls.Add(pnlCashContractData);
            tpContract.Location = new Point(4, 24);
            tpContract.Name = "tpContract";
            tpContract.Padding = new Padding(3);
            tpContract.Size = new Size(1054, 475);
            tpContract.TabIndex = 1;
            tpContract.Text = "بيانات العقد";
            // 
            // chkActions
            // 
            chkActions.AutoSize = true;
            chkActions.Location = new Point(928, 93);
            chkActions.Name = "chkActions";
            chkActions.Size = new Size(98, 19);
            chkActions.TabIndex = 211;
            chkActions.Text = "تفعيل الإجراءت";
            chkActions.UseVisualStyleBackColor = true;
            chkActions.CheckedChanged += chkActions_CheckedChanged;
            // 
            // gbActions
            // 
            gbActions.Controls.Add(label15);
            gbActions.Controls.Add(dtpFirstDueDate);
            gbActions.Controls.Add(label13);
            gbActions.Controls.Add(txtDepositRefundedAmount);
            gbActions.Controls.Add(lblDepositSettlement);
            gbActions.Controls.Add(label14);
            gbActions.Controls.Add(dtpDepositSettlement);
            gbActions.Controls.Add(rbDepositSettlement);
            gbActions.Controls.Add(rbTerminate);
            gbActions.Controls.Add(rbReturn);
            gbActions.Controls.Add(rbDeliver);
            gbActions.Controls.Add(lblActualTerminationDate);
            gbActions.Controls.Add(lblReturnDate);
            gbActions.Controls.Add(lblDeliveryDate);
            gbActions.Controls.Add(label12);
            gbActions.Controls.Add(dtpActualTerminationDate);
            gbActions.Controls.Add(label9);
            gbActions.Controls.Add(dtpReturnDate);
            gbActions.Controls.Add(label3);
            gbActions.Controls.Add(dtpDeliveryDate);
            gbActions.Enabled = false;
            gbActions.Location = new Point(575, 117);
            gbActions.Name = "gbActions";
            gbActions.RightToLeft = RightToLeft.Yes;
            gbActions.Size = new Size(451, 253);
            gbActions.TabIndex = 210;
            gbActions.TabStop = false;
            gbActions.Text = "الإجراءات";
            // 
            // label15
            // 
            label15.AllowDrop = true;
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(295, 45);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(139, 20);
            label15.TabIndex = 215;
            label15.Text = "تاريخ أول دقع مستحق";
            // 
            // dtpFirstDueDate
            // 
            dtpFirstDueDate.Location = new Point(19, 44);
            dtpFirstDueDate.Name = "dtpFirstDueDate";
            dtpFirstDueDate.Size = new Size(234, 23);
            dtpFirstDueDate.TabIndex = 216;
            // 
            // label13
            // 
            label13.AllowDrop = true;
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(296, 224);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(139, 20);
            label13.TabIndex = 214;
            label13.Text = "القيمة المستردة للعميل";
            // 
            // txtDepositRefundedAmount
            // 
            txtDepositRefundedAmount.Location = new Point(21, 223);
            txtDepositRefundedAmount.Name = "txtDepositRefundedAmount";
            txtDepositRefundedAmount.Size = new Size(234, 23);
            txtDepositRefundedAmount.TabIndex = 212;
            // 
            // lblDepositSettlement
            // 
            lblDepositSettlement.AllowDrop = true;
            lblDepositSettlement.AutoSize = true;
            lblDepositSettlement.BackColor = Color.AntiqueWhite;
            lblDepositSettlement.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepositSettlement.Location = new Point(179, 189);
            lblDepositSettlement.Margin = new Padding(4, 0, 4, 0);
            lblDepositSettlement.Name = "lblDepositSettlement";
            lblDepositSettlement.Size = new Size(76, 20);
            lblDepositSettlement.TabIndex = 213;
            lblDepositSettlement.Text = "مبلغ التأمين";
            // 
            // label14
            // 
            label14.AllowDrop = true;
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(306, 151);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(129, 20);
            label14.TabIndex = 211;
            label14.Text = "تاريخ الإنهاء المبكر";
            // 
            // dtpDepositSettlement
            // 
            dtpDepositSettlement.Location = new Point(21, 188);
            dtpDepositSettlement.Name = "dtpDepositSettlement";
            dtpDepositSettlement.Size = new Size(234, 23);
            dtpDepositSettlement.TabIndex = 212;
            // 
            // rbDepositSettlement
            // 
            rbDepositSettlement.AutoSize = true;
            rbDepositSettlement.Location = new Point(145, 23);
            rbDepositSettlement.Name = "rbDepositSettlement";
            rbDepositSettlement.Size = new Size(92, 19);
            rbDepositSettlement.TabIndex = 210;
            rbDepositSettlement.TabStop = true;
            rbDepositSettlement.Text = "تسوية التأمين";
            rbDepositSettlement.UseVisualStyleBackColor = true;
            // 
            // rbTerminate
            // 
            rbTerminate.AutoSize = true;
            rbTerminate.Location = new Point(34, 23);
            rbTerminate.Name = "rbTerminate";
            rbTerminate.Size = new Size(85, 19);
            rbTerminate.TabIndex = 209;
            rbTerminate.TabStop = true;
            rbTerminate.Text = "الإنهاء المبكر";
            rbTerminate.UseVisualStyleBackColor = true;
            // 
            // rbReturn
            // 
            rbReturn.AutoSize = true;
            rbReturn.Location = new Point(263, 23);
            rbReturn.Name = "rbReturn";
            rbReturn.Size = new Size(63, 19);
            rbReturn.TabIndex = 208;
            rbReturn.TabStop = true;
            rbReturn.Text = "الاستلام";
            rbReturn.UseVisualStyleBackColor = true;
            // 
            // rbDeliver
            // 
            rbDeliver.AutoSize = true;
            rbDeliver.Location = new Point(352, 23);
            rbDeliver.Name = "rbDeliver";
            rbDeliver.Size = new Size(61, 19);
            rbDeliver.TabIndex = 207;
            rbDeliver.TabStop = true;
            rbDeliver.Text = "التسليم";
            rbDeliver.UseVisualStyleBackColor = true;
            // 
            // lblActualTerminationDate
            // 
            lblActualTerminationDate.AllowDrop = true;
            lblActualTerminationDate.AutoSize = true;
            lblActualTerminationDate.BackColor = Color.AntiqueWhite;
            lblActualTerminationDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActualTerminationDate.Location = new Point(179, 151);
            lblActualTerminationDate.Margin = new Padding(4, 0, 4, 0);
            lblActualTerminationDate.Name = "lblActualTerminationDate";
            lblActualTerminationDate.Size = new Size(76, 20);
            lblActualTerminationDate.TabIndex = 206;
            lblActualTerminationDate.Text = "مبلغ التأمين";
            // 
            // lblReturnDate
            // 
            lblReturnDate.AllowDrop = true;
            lblReturnDate.AutoSize = true;
            lblReturnDate.BackColor = Color.AntiqueWhite;
            lblReturnDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReturnDate.Location = new Point(179, 113);
            lblReturnDate.Margin = new Padding(4, 0, 4, 0);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(76, 20);
            lblReturnDate.TabIndex = 205;
            lblReturnDate.Text = "مبلغ التأمين";
            // 
            // lblDeliveryDate
            // 
            lblDeliveryDate.AllowDrop = true;
            lblDeliveryDate.AutoSize = true;
            lblDeliveryDate.BackColor = Color.AntiqueWhite;
            lblDeliveryDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeliveryDate.Location = new Point(179, 75);
            lblDeliveryDate.Margin = new Padding(4, 0, 4, 0);
            lblDeliveryDate.Name = "lblDeliveryDate";
            lblDeliveryDate.Size = new Size(76, 20);
            lblDeliveryDate.TabIndex = 204;
            lblDeliveryDate.Text = "مبلغ التأمين";
            // 
            // label12
            // 
            label12.AllowDrop = true;
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(306, 189);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(128, 20);
            label12.TabIndex = 198;
            label12.Text = "تاريخ تسوية التأمين";
            // 
            // dtpActualTerminationDate
            // 
            dtpActualTerminationDate.Location = new Point(21, 150);
            dtpActualTerminationDate.Name = "dtpActualTerminationDate";
            dtpActualTerminationDate.Size = new Size(234, 23);
            dtpActualTerminationDate.TabIndex = 199;
            // 
            // label9
            // 
            label9.AllowDrop = true;
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(279, 113);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(156, 20);
            label9.TabIndex = 196;
            label9.Text = "تاريخ الاستلام من العميل";
            // 
            // dtpReturnDate
            // 
            dtpReturnDate.Location = new Point(21, 112);
            dtpReturnDate.Name = "dtpReturnDate";
            dtpReturnDate.Size = new Size(234, 23);
            dtpReturnDate.TabIndex = 197;
            // 
            // label3
            // 
            label3.AllowDrop = true;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(308, 75);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(127, 20);
            label3.TabIndex = 194;
            label3.Text = "تاريخ التسليم للعميل";
            // 
            // dtpDeliveryDate
            // 
            dtpDeliveryDate.Location = new Point(21, 74);
            dtpDeliveryDate.Name = "dtpDeliveryDate";
            dtpDeliveryDate.Size = new Size(234, 23);
            dtpDeliveryDate.TabIndex = 195;
            // 
            // pnlNonEditableData
            // 
            pnlNonEditableData.BorderStyle = BorderStyle.FixedSingle;
            pnlNonEditableData.Controls.Add(lblEndDate);
            pnlNonEditableData.Controls.Add(lblContractId);
            pnlNonEditableData.Controls.Add(label10);
            pnlNonEditableData.Controls.Add(label11);
            pnlNonEditableData.Location = new Point(575, 6);
            pnlNonEditableData.Name = "pnlNonEditableData";
            pnlNonEditableData.Size = new Size(451, 81);
            pnlNonEditableData.TabIndex = 192;
            // 
            // lblEndDate
            // 
            lblEndDate.AllowDrop = true;
            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndDate.Location = new Point(199, 12);
            lblEndDate.Margin = new Padding(4, 0, 4, 0);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(38, 20);
            lblEndDate.TabIndex = 195;
            lblEndDate.Text = "N/A";
            // 
            // lblContractId
            // 
            lblContractId.AllowDrop = true;
            lblContractId.AutoSize = true;
            lblContractId.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContractId.ForeColor = Color.Red;
            lblContractId.Location = new Point(212, 51);
            lblContractId.Margin = new Padding(4, 0, 4, 0);
            lblContractId.Name = "lblContractId";
            lblContractId.Size = new Size(25, 20);
            lblContractId.TabIndex = 194;
            lblContractId.Text = "Id";
            // 
            // label10
            // 
            label10.AllowDrop = true;
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(283, 12);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(126, 20);
            label10.TabIndex = 190;
            label10.Text = "تاريخ نهاية الإيجار";
            // 
            // label11
            // 
            label11.AllowDrop = true;
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(316, 51);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(58, 20);
            label11.TabIndex = 193;
            label11.Text = "العقد Id";
            // 
            // lblNotesTitle
            // 
            lblNotesTitle.AllowDrop = true;
            lblNotesTitle.AutoSize = true;
            lblNotesTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotesTitle.Location = new Point(952, 373);
            lblNotesTitle.Margin = new Padding(4, 0, 4, 0);
            lblNotesTitle.Name = "lblNotesTitle";
            lblNotesTitle.Size = new Size(62, 20);
            lblNotesTitle.TabIndex = 193;
            lblNotesTitle.Text = "ملاحظات";
            // 
            // txtContractNotes
            // 
            txtContractNotes.Location = new Point(575, 394);
            txtContractNotes.Multiline = true;
            txtContractNotes.Name = "txtContractNotes";
            txtContractNotes.Size = new Size(439, 75);
            txtContractNotes.TabIndex = 192;
            // 
            // pnlCashContractData
            // 
            pnlCashContractData.BackColor = Color.AntiqueWhite;
            pnlCashContractData.BorderStyle = BorderStyle.FixedSingle;
            pnlCashContractData.Controls.Add(label8);
            pnlCashContractData.Controls.Add(dtpContractDate);
            pnlCashContractData.Controls.Add(nudMonthsCount);
            pnlCashContractData.Controls.Add(label4);
            pnlCashContractData.Controls.Add(dtpStartDate);
            pnlCashContractData.Controls.Add(cbBuildings);
            pnlCashContractData.Controls.Add(label7);
            pnlCashContractData.Controls.Add(label1);
            pnlCashContractData.Controls.Add(txtSecurityDeposit);
            pnlCashContractData.Controls.Add(label5);
            pnlCashContractData.Controls.Add(txtRentAmount);
            pnlCashContractData.Controls.Add(cbApartments);
            pnlCashContractData.Controls.Add(label2);
            pnlCashContractData.Controls.Add(label6);
            pnlCashContractData.Dock = DockStyle.Left;
            pnlCashContractData.Location = new Point(3, 3);
            pnlCashContractData.Name = "pnlCashContractData";
            pnlCashContractData.Size = new Size(536, 469);
            pnlCashContractData.TabIndex = 163;
            // 
            // label8
            // 
            label8.AllowDrop = true;
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(388, 378);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(78, 20);
            label8.TabIndex = 188;
            label8.Text = "عدد الشهور";
            // 
            // dtpContractDate
            // 
            dtpContractDate.Location = new Point(114, 263);
            dtpContractDate.Name = "dtpContractDate";
            dtpContractDate.Size = new Size(234, 23);
            dtpContractDate.TabIndex = 214;
            // 
            // nudMonthsCount
            // 
            nudMonthsCount.Location = new Point(262, 377);
            nudMonthsCount.Name = "nudMonthsCount";
            nudMonthsCount.Size = new Size(86, 23);
            nudMonthsCount.TabIndex = 184;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.BackColor = Color.AntiqueWhite;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(389, 264);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 215;
            label4.Text = "تاريخ العقد";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(114, 320);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(234, 23);
            dtpStartDate.TabIndex = 210;
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "None", "User ID", "Person ID", "User Name", "Is Active", "Full Name", "Permissions" });
            cbBuildings.Location = new Point(62, 35);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(286, 23);
            cbBuildings.TabIndex = 197;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AllowDrop = true;
            label7.AutoSize = true;
            label7.BackColor = Color.AntiqueWhite;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(384, 321);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(86, 20);
            label7.TabIndex = 211;
            label7.Text = "بداية الإيجار";
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.BackColor = Color.AntiqueWhite;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(402, 36);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 199;
            label1.Text = "العمارة";
            // 
            // txtSecurityDeposit
            // 
            txtSecurityDeposit.BackColor = SystemColors.Info;
            txtSecurityDeposit.Location = new Point(165, 206);
            txtSecurityDeposit.Name = "txtSecurityDeposit";
            txtSecurityDeposit.Size = new Size(183, 23);
            txtSecurityDeposit.TabIndex = 207;
            txtSecurityDeposit.Validating += txtSecurityDeposit_Validating;
            // 
            // label5
            // 
            label5.AllowDrop = true;
            label5.AutoSize = true;
            label5.BackColor = Color.AntiqueWhite;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(387, 150);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(80, 20);
            label5.TabIndex = 201;
            label5.Text = "مبلغ الإيجار";
            // 
            // txtRentAmount
            // 
            txtRentAmount.BackColor = SystemColors.Info;
            txtRentAmount.Location = new Point(165, 149);
            txtRentAmount.Name = "txtRentAmount";
            txtRentAmount.Size = new Size(183, 23);
            txtRentAmount.TabIndex = 206;
            txtRentAmount.Validating += txtRentAmount_Validating;
            // 
            // cbApartments
            // 
            cbApartments.AllowDrop = true;
            cbApartments.DropDownStyle = ComboBoxStyle.DropDownList;
            cbApartments.FormattingEnabled = true;
            cbApartments.Location = new Point(62, 92);
            cbApartments.Margin = new Padding(4, 3, 4, 3);
            cbApartments.Name = "cbApartments";
            cbApartments.Size = new Size(286, 23);
            cbApartments.TabIndex = 198;
            cbApartments.Validating += cbApartments_Validating;
            // 
            // label2
            // 
            label2.AllowDrop = true;
            label2.AutoSize = true;
            label2.BackColor = Color.AntiqueWhite;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(406, 93);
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
            label6.Location = new Point(389, 207);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 203;
            label6.Text = "مبلغ التأمين";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(840, 567);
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
            btnClose.Location = new Point(647, 567);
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
            lblTitle.Location = new Point(394, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(324, 39);
            lblTitle.TabIndex = 165;
            lblTitle.Tag = "MainTitle";
            lblTitle.Text = "إضافة و تعديل عقد إيجار";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmAddEditRentalContract
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 622);
            Controls.Add(tcContract);
            Controls.Add(btnSave);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmAddEditRentalContract";
            Text = "frmAddEditRentalContract";
            Load += frmAddEditRentalContract_Load;
            tcContract.ResumeLayout(false);
            tpPerson.ResumeLayout(false);
            tpContract.ResumeLayout(false);
            tpContract.PerformLayout();
            gbActions.ResumeLayout(false);
            gbActions.PerformLayout();
            pnlNonEditableData.ResumeLayout(false);
            pnlNonEditableData.PerformLayout();
            pnlCashContractData.ResumeLayout(false);
            pnlCashContractData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMonthsCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tcContract;
        private TabPage tpPerson;
        private Button btnNext;
        private People.Controls.ctrlSearchPerson ctrlSearchPerson1;
        private Button btnSave;
        private Button btnClose;
        private Label lblTitle;
        private DateTimePicker dtpReturnDate;
        private TabPage tpContract;
        private Label lblNotesTitle;
        private TextBox txtContractNotes;
        private Label lblContractId;
        private Label label11;
        private Label label8;
        private NumericUpDown nudMonthsCount;
        private DateTimePicker dtpStartDate;
        private Label label7;
        private Label label10;
        private Panel pnlCashContractData;
        private DateTimePicker dtpContractDate;
        private Label label4;
        private ComboBox cbBuildings;
        private Label label1;
        private TextBox txtSecurityDeposit;
        private Label label5;
        private TextBox txtRentAmount;
        private ComboBox cbApartments;
        private Label label2;
        private Label label6;
        private Panel pnlNonEditableData;
        private Label label9;
        private Label label3;
        private DateTimePicker dtpDeliveryDate;
        private Label label12;
        private DateTimePicker dtpActualTerminationDate;
        private Label lblActualTerminationDate;
        private Label lblReturnDate;
        private Label lblDeliveryDate;
        private RadioButton rbTerminate;
        private RadioButton rbReturn;
        private RadioButton rbDeliver;
        private CheckBox chkActions;
        private GroupBox gbActions;
        private RadioButton rbDepositSettlement;
        private Label lblEndDate;
        private Label lblDepositSettlement;
        private Label label14;
        private DateTimePicker dtpDepositSettlement;
        private ErrorProvider errorProvider1;
        private TextBox txtDepositRefundedAmount;
        private Label label13;
        private Label label15;
        private DateTimePicker dtpFirstDueDate;
    }
}