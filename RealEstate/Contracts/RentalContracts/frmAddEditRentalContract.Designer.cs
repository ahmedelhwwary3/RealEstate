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
            pnlEditableData = new Panel();
            label15 = new Label();
            dtpFirstDueDate = new DateTimePicker();
            dtpContractDate = new DateTimePicker();
            label4 = new Label();
            label7 = new Label();
            dtpStartDate = new DateTimePicker();
            panel1 = new Panel();
            lblEndDate = new Label();
            lblContractId = new Label();
            label10 = new Label();
            label11 = new Label();
            lblNotesTitle = new Label();
            txtContractNotes = new TextBox();
            pnlNonEditableData = new Panel();
            label8 = new Label();
            nudMonthsCount = new NumericUpDown();
            cbBuildings = new ComboBox();
            label22 = new Label();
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
            pnlEditableData.SuspendLayout();
            panel1.SuspendLayout();
            pnlNonEditableData.SuspendLayout();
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
            tpContract.Controls.Add(pnlEditableData);
            tpContract.Controls.Add(panel1);
            tpContract.Controls.Add(lblNotesTitle);
            tpContract.Controls.Add(txtContractNotes);
            tpContract.Controls.Add(pnlNonEditableData);
            tpContract.Location = new Point(4, 24);
            tpContract.Name = "tpContract";
            tpContract.Padding = new Padding(3);
            tpContract.Size = new Size(1054, 475);
            tpContract.TabIndex = 1;
            tpContract.Text = "بيانات العقد";
            // 
            // pnlEditableData
            // 
            pnlEditableData.BorderStyle = BorderStyle.FixedSingle;
            pnlEditableData.Controls.Add(label15);
            pnlEditableData.Controls.Add(dtpFirstDueDate);
            pnlEditableData.Controls.Add(dtpContractDate);
            pnlEditableData.Controls.Add(label4);
            pnlEditableData.Controls.Add(label7);
            pnlEditableData.Controls.Add(dtpStartDate);
            pnlEditableData.Location = new Point(575, 145);
            pnlEditableData.Name = "pnlEditableData";
            pnlEditableData.Size = new Size(451, 171);
            pnlEditableData.TabIndex = 219;
            // 
            // label15
            // 
            label15.AllowDrop = true;
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(282, 128);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(139, 20);
            label15.TabIndex = 217;
            label15.Text = "تاريخ أول دقع مستحق";
            // 
            // dtpFirstDueDate
            // 
            dtpFirstDueDate.Location = new Point(27, 127);
            dtpFirstDueDate.Name = "dtpFirstDueDate";
            dtpFirstDueDate.Size = new Size(234, 23);
            dtpFirstDueDate.TabIndex = 218;
            dtpFirstDueDate.Validating += dtpFirstDueDate_Validating;
            // 
            // dtpContractDate
            // 
            dtpContractDate.Location = new Point(27, 15);
            dtpContractDate.Name = "dtpContractDate";
            dtpContractDate.Size = new Size(234, 23);
            dtpContractDate.TabIndex = 214;
            // 
            // label4
            // 
            label4.AllowDrop = true;
            label4.AutoSize = true;
            label4.BackColor = Color.Snow;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(313, 16);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 215;
            label4.Text = "تاريخ العقد";
            // 
            // label7
            // 
            label7.AllowDrop = true;
            label7.AutoSize = true;
            label7.BackColor = Color.Snow;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(308, 72);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(86, 20);
            label7.TabIndex = 211;
            label7.Text = "بداية الإيجار";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(27, 71);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(234, 23);
            dtpStartDate.TabIndex = 210;
            dtpStartDate.Validating += dtpStartDate_Validating;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblEndDate);
            panel1.Controls.Add(lblContractId);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label11);
            panel1.Location = new Point(575, 29);
            panel1.Name = "panel1";
            panel1.Size = new Size(451, 101);
            panel1.TabIndex = 192;
            // 
            // lblEndDate
            // 
            lblEndDate.AllowDrop = true;
            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndDate.Location = new Point(76, 12);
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
            lblContractId.Location = new Point(93, 67);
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
            label11.Location = new Point(320, 67);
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
            lblNotesTitle.Location = new Point(964, 329);
            lblNotesTitle.Margin = new Padding(4, 0, 4, 0);
            lblNotesTitle.Name = "lblNotesTitle";
            lblNotesTitle.Size = new Size(62, 20);
            lblNotesTitle.TabIndex = 193;
            lblNotesTitle.Text = "ملاحظات";
            // 
            // txtContractNotes
            // 
            txtContractNotes.Location = new Point(575, 352);
            txtContractNotes.Multiline = true;
            txtContractNotes.Name = "txtContractNotes";
            txtContractNotes.Size = new Size(451, 99);
            txtContractNotes.TabIndex = 192;
            // 
            // pnlNonEditableData
            // 
            pnlNonEditableData.BackColor = Color.AntiqueWhite;
            pnlNonEditableData.BorderStyle = BorderStyle.FixedSingle;
            pnlNonEditableData.Controls.Add(label8);
            pnlNonEditableData.Controls.Add(nudMonthsCount);
            pnlNonEditableData.Controls.Add(cbBuildings);
            pnlNonEditableData.Controls.Add(label22);
            pnlNonEditableData.Controls.Add(txtSecurityDeposit);
            pnlNonEditableData.Controls.Add(label5);
            pnlNonEditableData.Controls.Add(txtRentAmount);
            pnlNonEditableData.Controls.Add(cbApartments);
            pnlNonEditableData.Controls.Add(label2);
            pnlNonEditableData.Controls.Add(label6);
            pnlNonEditableData.Dock = DockStyle.Left;
            pnlNonEditableData.Location = new Point(3, 3);
            pnlNonEditableData.Name = "pnlNonEditableData";
            pnlNonEditableData.Size = new Size(536, 469);
            pnlNonEditableData.TabIndex = 163;
            // 
            // label8
            // 
            label8.AllowDrop = true;
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(391, 352);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(78, 20);
            label8.TabIndex = 188;
            label8.Text = "عدد الشهور";
            // 
            // nudMonthsCount
            // 
            nudMonthsCount.Location = new Point(262, 351);
            nudMonthsCount.Name = "nudMonthsCount";
            nudMonthsCount.Size = new Size(86, 23);
            nudMonthsCount.TabIndex = 184;
            // 
            // cbBuildings
            // 
            cbBuildings.AllowDrop = true;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
            cbBuildings.FormattingEnabled = true;
            cbBuildings.Items.AddRange(new object[] { "Active", "User ID", "PersonType ID", "User SearchText", "Is IsActive", "Full SearchText", "Permissions" });
            cbBuildings.Location = new Point(62, 83);
            cbBuildings.Margin = new Padding(4, 3, 4, 3);
            cbBuildings.Name = "cbBuildings";
            cbBuildings.Size = new Size(286, 23);
            cbBuildings.TabIndex = 197;
            cbBuildings.SelectedIndexChanged += cbBuildings_SelectedIndexChanged;
            // 
            // label22
            // 
            label22.AllowDrop = true;
            label22.AutoSize = true;
            label22.BackColor = Color.AntiqueWhite;
            label22.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(405, 84);
            label22.Margin = new Padding(4, 0, 4, 0);
            label22.Name = "label22";
            label22.Size = new Size(51, 20);
            label22.TabIndex = 199;
            label22.Text = "العمارة";
            // 
            // txtSecurityDeposit
            // 
            txtSecurityDeposit.BackColor = SystemColors.Info;
            txtSecurityDeposit.Location = new Point(165, 284);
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
            label5.Location = new Point(390, 218);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(80, 20);
            label5.TabIndex = 201;
            label5.Text = "مبلغ الإيجار";
            // 
            // txtRentAmount
            // 
            txtRentAmount.BackColor = SystemColors.Info;
            txtRentAmount.Location = new Point(165, 217);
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
            cbApartments.Location = new Point(62, 150);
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
            label2.Location = new Point(409, 151);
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
            label6.Location = new Point(392, 285);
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
            lblTitle.Location = new Point(409, 9);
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
            pnlEditableData.ResumeLayout(false);
            pnlEditableData.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlNonEditableData.ResumeLayout(false);
            pnlNonEditableData.PerformLayout();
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
        private Panel pnlNonEditableData;
        private DateTimePicker dtpContractDate;
        private Label label4;
        private ComboBox cbBuildings;
        private Label label22;
        private TextBox txtSecurityDeposit;
        private Label label5;
        private TextBox txtRentAmount;
        private ComboBox cbApartments;
        private Label label2;
        private Label label6;
        private Panel panel1;
        private Label lblEndDate;
        private ErrorProvider errorProvider1;
        private Label label15;
        private DateTimePicker dtpFirstDueDate;
        private Panel pnlEditableData;
    }
}