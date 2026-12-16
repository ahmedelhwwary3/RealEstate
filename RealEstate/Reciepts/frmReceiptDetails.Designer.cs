namespace RealEstate.Reciepts
{
    partial class frmReceiptDetails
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
            llPersonDetails = new LinkLabel();
            llApartmentDetails = new LinkLabel();
            panel2 = new Panel();
            lblContractId = new Label();
            label7 = new Label();
            lblContractType = new Label();
            label12 = new Label();
            lblApartmentNumber = new Label();
            label3 = new Label();
            label8 = new Label();
            lblReceiptNumber = new Label();
            lblBuildingName = new Label();
            label4 = new Label();
            panel1 = new Panel();
            lblAllocationType = new Label();
            label5 = new Label();
            lblAmount = new Label();
            lblReceiptDate = new Label();
            label11 = new Label();
            label16 = new Label();
            lblFullName = new Label();
            lblPersonId = new Label();
            label13 = new Label();
            label2 = new Label();
            btnClose = new Button();
            lblTitle = new Label();
            lblNotes = new Label();
            llContractDetails = new LinkLabel();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // llPersonDetails
            // 
            llPersonDetails.AutoSize = true;
            llPersonDetails.Font = new Font("Microsoft Sans Serif", 12F);
            llPersonDetails.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llPersonDetails.Location = new Point(542, 75);
            llPersonDetails.Margin = new Padding(4, 0, 4, 0);
            llPersonDetails.Name = "llPersonDetails";
            llPersonDetails.Size = new Size(82, 20);
            llPersonDetails.TabIndex = 256;
            llPersonDetails.TabStop = true;
            llPersonDetails.Text = "تفاصيل العميل";
            llPersonDetails.LinkClicked += llPersonDetails_LinkClicked;
            // 
            // llApartmentDetails
            // 
            llApartmentDetails.AutoSize = true;
            llApartmentDetails.Font = new Font("Microsoft Sans Serif", 12F);
            llApartmentDetails.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llApartmentDetails.Location = new Point(647, 75);
            llApartmentDetails.Margin = new Padding(4, 0, 4, 0);
            llApartmentDetails.Name = "llApartmentDetails";
            llApartmentDetails.Size = new Size(80, 20);
            llApartmentDetails.TabIndex = 255;
            llApartmentDetails.TabStop = true;
            llApartmentDetails.Text = "تفاصيل الشقة";
            llApartmentDetails.LinkClicked += llApartmentDetails_LinkClicked;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblContractId);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(lblContractType);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(lblApartmentNumber);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(lblReceiptNumber);
            panel2.Controls.Add(lblBuildingName);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(9, 102);
            panel2.Name = "panel2";
            panel2.Size = new Size(348, 233);
            panel2.TabIndex = 249;
            // 
            // lblContractId
            // 
            lblContractId.AutoSize = true;
            lblContractId.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContractId.ForeColor = Color.Green;
            lblContractId.Location = new Point(26, 55);
            lblContractId.Margin = new Padding(4, 0, 4, 0);
            lblContractId.Name = "lblContractId";
            lblContractId.Size = new Size(70, 20);
            lblContractId.TabIndex = 199;
            lblContractId.Text = "اسم المبنى";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(263, 55);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(58, 20);
            label7.TabIndex = 198;
            label7.Text = "العقد Id";
            // 
            // lblContractType
            // 
            lblContractType.AutoSize = true;
            lblContractType.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContractType.ForeColor = Color.Green;
            lblContractType.Location = new Point(26, 99);
            lblContractType.Margin = new Padding(4, 0, 4, 0);
            lblContractType.Name = "lblContractType";
            lblContractType.Size = new Size(70, 20);
            lblContractType.TabIndex = 195;
            lblContractType.Text = "اسم المبنى";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(256, 99);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(65, 20);
            label12.TabIndex = 185;
            label12.Text = "نوع العقد";
            // 
            // lblApartmentNumber
            // 
            lblApartmentNumber.AutoSize = true;
            lblApartmentNumber.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApartmentNumber.ForeColor = Color.Green;
            lblApartmentNumber.Location = new Point(26, 187);
            lblApartmentNumber.Margin = new Padding(4, 0, 4, 0);
            lblApartmentNumber.Name = "lblApartmentNumber";
            lblApartmentNumber.Size = new Size(70, 20);
            lblApartmentNumber.TabIndex = 214;
            lblApartmentNumber.Text = "اسم المبنى";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(238, 11);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 185;
            label3.Text = "رقم الإيصال";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(254, 187);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(67, 20);
            label8.TabIndex = 213;
            label8.Text = "رقم الشقة";
            // 
            // lblReceiptNumber
            // 
            lblReceiptNumber.AutoSize = true;
            lblReceiptNumber.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReceiptNumber.ForeColor = Color.Green;
            lblReceiptNumber.Location = new Point(26, 11);
            lblReceiptNumber.Margin = new Padding(4, 0, 4, 0);
            lblReceiptNumber.Name = "lblReceiptNumber";
            lblReceiptNumber.Size = new Size(70, 20);
            lblReceiptNumber.TabIndex = 188;
            lblReceiptNumber.Text = "اسم المبنى";
            // 
            // lblBuildingName
            // 
            lblBuildingName.AutoSize = true;
            lblBuildingName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuildingName.ForeColor = Color.Green;
            lblBuildingName.Location = new Point(26, 143);
            lblBuildingName.Margin = new Padding(4, 0, 4, 0);
            lblBuildingName.Name = "lblBuildingName";
            lblBuildingName.Size = new Size(70, 20);
            lblBuildingName.TabIndex = 211;
            lblBuildingName.Text = "اسم المبنى";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(277, 143);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(44, 20);
            label4.TabIndex = 190;
            label4.Text = "المبنى";
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblAllocationType);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lblAmount);
            panel1.Controls.Add(lblReceiptDate);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(lblFullName);
            panel1.Controls.Add(lblPersonId);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(405, 102);
            panel1.Name = "panel1";
            panel1.Size = new Size(348, 233);
            panel1.TabIndex = 248;
            // 
            // lblAllocationType
            // 
            lblAllocationType.AutoSize = true;
            lblAllocationType.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAllocationType.ForeColor = Color.Red;
            lblAllocationType.Location = new Point(27, 143);
            lblAllocationType.Margin = new Padding(4, 0, 4, 0);
            lblAllocationType.Name = "lblAllocationType";
            lblAllocationType.Size = new Size(70, 20);
            lblAllocationType.TabIndex = 220;
            lblAllocationType.Text = "اسم المبنى";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(258, 143);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 219;
            label5.Text = "نوع الدفع";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmount.ForeColor = Color.Red;
            lblAmount.Location = new Point(27, 187);
            lblAmount.Margin = new Padding(4, 0, 4, 0);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(70, 20);
            lblAmount.TabIndex = 218;
            lblAmount.Text = "اسم المبنى";
            // 
            // lblReceiptDate
            // 
            lblReceiptDate.AutoSize = true;
            lblReceiptDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReceiptDate.ForeColor = Color.Green;
            lblReceiptDate.Location = new Point(27, 99);
            lblReceiptDate.Margin = new Padding(4, 0, 4, 0);
            lblReceiptDate.Name = "lblReceiptDate";
            lblReceiptDate.Size = new Size(70, 20);
            lblReceiptDate.TabIndex = 216;
            lblReceiptDate.Text = "اسم المبنى";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(226, 99);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(97, 20);
            label11.TabIndex = 215;
            label11.Text = "تاريخ الإيصال";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(282, 187);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(41, 20);
            label16.TabIndex = 217;
            label16.Text = "المبلغ";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.Green;
            lblFullName.Location = new Point(27, 55);
            lblFullName.Margin = new Padding(4, 0, 4, 0);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(70, 20);
            lblFullName.TabIndex = 212;
            lblFullName.Text = "اسم المبنى";
            // 
            // lblPersonId
            // 
            lblPersonId.AutoSize = true;
            lblPersonId.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPersonId.ForeColor = Color.Green;
            lblPersonId.Location = new Point(27, 11);
            lblPersonId.Margin = new Padding(4, 0, 4, 0);
            lblPersonId.Name = "lblPersonId";
            lblPersonId.Size = new Size(70, 20);
            lblPersonId.TabIndex = 210;
            lblPersonId.Text = "اسم المبنى";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(237, 55);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(86, 20);
            label13.TabIndex = 207;
            label13.Text = "الاسم بالكامل";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(247, 11);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 189;
            label2.Text = "الشخص Id";
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(542, 351);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 244;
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
            lblTitle.Location = new Point(245, 12);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(264, 39);
            lblTitle.TabIndex = 243;
            lblTitle.Tag = "";
            lblTitle.Text = "تفاصيل إيصال الدفع";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotes.ForeColor = Color.Red;
            lblNotes.Location = new Point(75, 364);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(70, 20);
            lblNotes.TabIndex = 219;
            lblNotes.Text = "اسم المبنى";
            // 
            // llContractDetails
            // 
            llContractDetails.AutoSize = true;
            llContractDetails.Font = new Font("Microsoft Sans Serif", 12F);
            llContractDetails.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llContractDetails.Location = new Point(437, 75);
            llContractDetails.Margin = new Padding(4, 0, 4, 0);
            llContractDetails.Name = "llContractDetails";
            llContractDetails.Size = new Size(75, 20);
            llContractDetails.TabIndex = 257;
            llContractDetails.TabStop = true;
            llContractDetails.Text = "تفاصيل العقد";
            llContractDetails.LinkClicked += llContractDetails_LinkClicked;
            // 
            // frmReceiptDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(766, 405);
            Controls.Add(llContractDetails);
            Controls.Add(lblNotes);
            Controls.Add(llPersonDetails);
            Controls.Add(llApartmentDetails);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmReceiptDetails";
            Text = "frmReceiptDetails";
            Load += frmReceiptDetails_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private LinkLabel llPersonDetails;
        private LinkLabel llApartmentDetails;
        private Panel panel2;
        private Label lblContractId;
        private Label label7;
        private Label lblContractType;
        private Label label12;
        private Panel panel1;
        private Label lblReceiptDate;
        private Label label11;
        private Label lblApartmentNumber;
        private Label label8;
        private Label lblBuildingName;
        private Label lblFullName;
        private Label lblPersonId;
        private Label label13;
        private Label label2;
        private Label label4;
        private Label lblReceiptNumber;
        private Label label3;
        private Button btnClose;
        private Label lblTitle;
        private Label lblAmount;
        private Label label16;
        private Label lblNotes;
        private Label lblAllocationType;
        private Label label5;
        private LinkLabel llContractDetails;
    }
}