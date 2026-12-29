namespace RealEstate.Contracts.RentalContracts
{
    partial class frmRentalContractDetails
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
            dgvRentalInstallments = new DataGridView();
            lblInstallments = new Label();
            btnExportExcel = new Button();
            btnRefresh = new Button();
            panel2 = new Panel();
            label14 = new Label();
            lblDepositRefundedAmount = new Label();
            label6 = new Label();
            lblDepositAmount = new Label();
            lblDurationMonths = new Label();
            label7 = new Label();
            label5 = new Label();
            lblTotalDueAmount = new Label();
            lblRentAmount = new Label();
            lblRemaining = new Label();
            label9 = new Label();
            label10 = new Label();
            lblTotalPaid = new Label();
            label12 = new Label();
            panel1 = new Panel();
            lblBuilidng = new Label();
            label16 = new Label();
            lblEndDate = new Label();
            label11 = new Label();
            lblStartDate = new Label();
            label8 = new Label();
            lblContractDate = new Label();
            lblRentalContractStatus = new Label();
            lblApartmentNumber = new Label();
            label13 = new Label();
            asdsdad = new Label();
            label4 = new Label();
            lblCustomerName = new Label();
            label3 = new Label();
            lblCount = new Label();
            label1 = new Label();
            llReciepts = new LinkLabel();
            btnClose = new Button();
            lblTitle = new Label();
            lblNotes = new Label();
            llBuildingDetails = new LinkLabel();
            llApartmentDetails = new LinkLabel();
            groupBox1 = new GroupBox();
            lblDepositSettlementDate = new Label();
            lblReturnDate = new Label();
            lblDeliveryDate = new Label();
            label22 = new Label();
            label24 = new Label();
            lblActualTerminationDate = new Label();
            label23 = new Label();
            asdasd = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRentalInstallments).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRentalInstallments
            // 
            dgvRentalInstallments.AllowUserToAddRows = false;
            dgvRentalInstallments.AllowUserToDeleteRows = false;
            dgvRentalInstallments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRentalInstallments.Location = new Point(13, 473);
            dgvRentalInstallments.Margin = new Padding(4, 3, 4, 3);
            dgvRentalInstallments.Name = "dgvRentalInstallments";
            dgvRentalInstallments.ReadOnly = true;
            dgvRentalInstallments.Size = new Size(739, 339);
            dgvRentalInstallments.TabIndex = 235;
            dgvRentalInstallments.CellFormatting += dgvSaleInstallments_CellFormatting;
            dgvRentalInstallments.DataBindingComplete += dgvSaleInstallments_DataBindingComplete;
            // 
            // lblInstallments
            // 
            lblInstallments.AutoSize = true;
            lblInstallments.BackColor = Color.White;
            lblInstallments.Font = new Font("Microsoft Sans Serif", 26.25F);
            lblInstallments.ForeColor = Color.FromArgb(192, 0, 0);
            lblInstallments.Location = new Point(636, 431);
            lblInstallments.Margin = new Padding(4, 0, 4, 0);
            lblInstallments.Name = "lblInstallments";
            lblInstallments.Size = new Size(103, 39);
            lblInstallments.TabIndex = 236;
            lblInstallments.Tag = "MainTitle";
            lblInstallments.Text = "الأقساط";
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(454, 405);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 238;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(534, 406);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 237;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label14);
            panel2.Controls.Add(lblDepositRefundedAmount);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(lblDepositAmount);
            panel2.Controls.Add(lblDurationMonths);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(lblTotalDueAmount);
            panel2.Controls.Add(lblRentAmount);
            panel2.Controls.Add(lblRemaining);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(lblTotalPaid);
            panel2.Controls.Add(label12);
            panel2.Location = new Point(9, 66);
            panel2.Name = "panel2";
            panel2.Size = new Size(348, 233);
            panel2.TabIndex = 234;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(171, 192);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(158, 20);
            label14.TabIndex = 203;
            label14.Text = "المسترد للعميل من التأمين";
            // 
            // lblDepositRefundedAmount
            // 
            lblDepositRefundedAmount.AutoSize = true;
            lblDepositRefundedAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepositRefundedAmount.ForeColor = Color.Green;
            lblDepositRefundedAmount.Location = new Point(27, 192);
            lblDepositRefundedAmount.Margin = new Padding(4, 0, 4, 0);
            lblDepositRefundedAmount.Name = "lblDepositRefundedAmount";
            lblDepositRefundedAmount.Size = new Size(70, 20);
            lblDepositRefundedAmount.TabIndex = 202;
            lblDepositRefundedAmount.Text = "اسم المبنى";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(252, 162);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(77, 20);
            label6.TabIndex = 201;
            label6.Text = "قيمة التأمين";
            // 
            // lblDepositAmount
            // 
            lblDepositAmount.AutoSize = true;
            lblDepositAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepositAmount.ForeColor = Color.Green;
            lblDepositAmount.Location = new Point(27, 162);
            lblDepositAmount.Margin = new Padding(4, 0, 4, 0);
            lblDepositAmount.Name = "lblDepositAmount";
            lblDepositAmount.Size = new Size(70, 20);
            lblDepositAmount.TabIndex = 200;
            lblDepositAmount.Text = "اسم المبنى";
            // 
            // lblDurationMonths
            // 
            lblDurationMonths.AutoSize = true;
            lblDurationMonths.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDurationMonths.ForeColor = Color.Green;
            lblDurationMonths.Location = new Point(27, 12);
            lblDurationMonths.Margin = new Padding(4, 0, 4, 0);
            lblDurationMonths.Name = "lblDurationMonths";
            lblDurationMonths.Size = new Size(70, 20);
            lblDurationMonths.TabIndex = 199;
            lblDurationMonths.Text = "اسم المبنى";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(249, 12);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(80, 20);
            label7.TabIndex = 198;
            label7.Text = "عدد الأقساط";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(227, 72);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(102, 20);
            label5.TabIndex = 197;
            label5.Text = "إجمالي المستحق";
            // 
            // lblTotalDueAmount
            // 
            lblTotalDueAmount.AutoSize = true;
            lblTotalDueAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalDueAmount.ForeColor = Color.Green;
            lblTotalDueAmount.Location = new Point(27, 72);
            lblTotalDueAmount.Margin = new Padding(4, 0, 4, 0);
            lblTotalDueAmount.Name = "lblTotalDueAmount";
            lblTotalDueAmount.Size = new Size(70, 20);
            lblTotalDueAmount.TabIndex = 196;
            lblTotalDueAmount.Text = "اسم المبنى";
            // 
            // lblRentAmount
            // 
            lblRentAmount.AutoSize = true;
            lblRentAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRentAmount.ForeColor = Color.Green;
            lblRentAmount.Location = new Point(27, 42);
            lblRentAmount.Margin = new Padding(4, 0, 4, 0);
            lblRentAmount.Name = "lblRentAmount";
            lblRentAmount.Size = new Size(70, 20);
            lblRentAmount.TabIndex = 195;
            lblRentAmount.Text = "اسم المبنى";
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemaining.ForeColor = Color.Red;
            lblRemaining.Location = new Point(27, 132);
            lblRemaining.Margin = new Padding(4, 0, 4, 0);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(70, 20);
            lblRemaining.TabIndex = 194;
            lblRemaining.Text = "اسم المبنى";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(235, 132);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(94, 20);
            label9.TabIndex = 190;
            label9.Text = "إجمالي المتبقي";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(232, 102);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(97, 20);
            label10.TabIndex = 189;
            label10.Text = "إجمالي المدفوع";
            // 
            // lblTotalPaid
            // 
            lblTotalPaid.AutoSize = true;
            lblTotalPaid.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPaid.ForeColor = Color.Green;
            lblTotalPaid.Location = new Point(27, 102);
            lblTotalPaid.Margin = new Padding(4, 0, 4, 0);
            lblTotalPaid.Name = "lblTotalPaid";
            lblTotalPaid.Size = new Size(70, 20);
            lblTotalPaid.TabIndex = 188;
            lblTotalPaid.Text = "اسم المبنى";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(214, 42);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(115, 20);
            label12.TabIndex = 185;
            label12.Text = "قيمة القسط الواحد";
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblBuilidng);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(lblEndDate);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(lblStartDate);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(lblContractDate);
            panel1.Controls.Add(lblRentalContractStatus);
            panel1.Controls.Add(lblApartmentNumber);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(asdsdad);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lblCustomerName);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(400, 66);
            panel1.Name = "panel1";
            panel1.Size = new Size(348, 233);
            panel1.TabIndex = 233;
            // 
            // lblBuilidng
            // 
            lblBuilidng.AutoSize = true;
            lblBuilidng.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuilidng.ForeColor = Color.Green;
            lblBuilidng.Location = new Point(30, 72);
            lblBuilidng.Margin = new Padding(4, 0, 4, 0);
            lblBuilidng.Name = "lblBuilidng";
            lblBuilidng.Size = new Size(70, 20);
            lblBuilidng.TabIndex = 218;
            lblBuilidng.Text = "اسم المبنى";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(286, 72);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(44, 20);
            label16.TabIndex = 217;
            label16.Text = "المبنى";
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndDate.ForeColor = Color.Green;
            lblEndDate.Location = new Point(30, 192);
            lblEndDate.Margin = new Padding(4, 0, 4, 0);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(70, 20);
            lblEndDate.TabIndex = 216;
            lblEndDate.Text = "اسم المبنى";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(219, 192);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(111, 20);
            label11.TabIndex = 215;
            label11.Text = "تاريخ نهاية العقد";
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStartDate.ForeColor = Color.Green;
            lblStartDate.Location = new Point(30, 162);
            lblStartDate.Margin = new Padding(4, 0, 4, 0);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(70, 20);
            lblStartDate.TabIndex = 214;
            lblStartDate.Text = "اسم المبنى";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(220, 162);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(110, 20);
            label8.TabIndex = 213;
            label8.Text = "تاريخ بداية العقد";
            // 
            // lblContractDate
            // 
            lblContractDate.AutoSize = true;
            lblContractDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContractDate.ForeColor = Color.Green;
            lblContractDate.Location = new Point(30, 132);
            lblContractDate.Margin = new Padding(4, 0, 4, 0);
            lblContractDate.Name = "lblContractDate";
            lblContractDate.Size = new Size(70, 20);
            lblContractDate.TabIndex = 211;
            lblContractDate.Text = "اسم المبنى";
            // 
            // lblRentalContractStatus
            // 
            lblRentalContractStatus.AutoSize = true;
            lblRentalContractStatus.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRentalContractStatus.ForeColor = Color.Green;
            lblRentalContractStatus.Location = new Point(30, 102);
            lblRentalContractStatus.Margin = new Padding(4, 0, 4, 0);
            lblRentalContractStatus.Name = "lblRentalContractStatus";
            lblRentalContractStatus.Size = new Size(70, 20);
            lblRentalContractStatus.TabIndex = 212;
            lblRentalContractStatus.Text = "اسم المبنى";
            // 
            // lblApartmentNumber
            // 
            lblApartmentNumber.AutoSize = true;
            lblApartmentNumber.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApartmentNumber.ForeColor = Color.Green;
            lblApartmentNumber.Location = new Point(30, 42);
            lblApartmentNumber.Margin = new Padding(4, 0, 4, 0);
            lblApartmentNumber.Name = "lblApartmentNumber";
            lblApartmentNumber.Size = new Size(70, 20);
            lblApartmentNumber.TabIndex = 210;
            lblApartmentNumber.Text = "اسم المبنى";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(262, 102);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(68, 20);
            label13.TabIndex = 207;
            label13.Text = "حالة العقد";
            // 
            // asdsdad
            // 
            asdsdad.AutoSize = true;
            asdsdad.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            asdsdad.Location = new Point(263, 42);
            asdsdad.Margin = new Padding(4, 0, 4, 0);
            asdsdad.Name = "asdsdad";
            asdsdad.Size = new Size(67, 20);
            asdsdad.TabIndex = 189;
            asdsdad.Text = "رقم الشقة";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(212, 132);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(118, 20);
            label4.TabIndex = 190;
            label4.Text = "تاريخ تحرير العقد";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomerName.ForeColor = Color.Green;
            lblCustomerName.Location = new Point(30, 12);
            lblCustomerName.Margin = new Padding(4, 0, 4, 0);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(70, 20);
            lblCustomerName.TabIndex = 188;
            lblCustomerName.Text = "اسم المبنى";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(259, 12);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 185;
            label3.Text = "اسم العميل";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(121, 832);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 232;
            lblCount.Text = "???";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 832);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 231;
            label1.Text = "الإجمالي";
            // 
            // llReciepts
            // 
            llReciepts.AutoSize = true;
            llReciepts.Font = new Font("Microsoft Sans Serif", 12F);
            llReciepts.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llReciepts.Location = new Point(595, 37);
            llReciepts.Margin = new Padding(4, 0, 4, 0);
            llReciepts.Name = "llReciepts";
            llReciepts.Size = new Size(82, 20);
            llReciepts.TabIndex = 230;
            llReciepts.TabStop = true;
            llReciepts.Text = "إيصالات الدفع";
            llReciepts.LinkClicked += llReciepts_LinkClicked;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(520, 818);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 229;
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
            lblTitle.Location = new Point(245, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(257, 39);
            lblTitle.TabIndex = 228;
            lblTitle.Tag = "";
            lblTitle.Text = "تفاصيل عقد الإيجار";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotes.ForeColor = Color.Red;
            lblNotes.Location = new Point(13, 427);
            lblNotes.Margin = new Padding(4, 0, 4, 0);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(62, 20);
            lblNotes.TabIndex = 239;
            lblNotes.Text = "ملاحظات";
            // 
            // llBuildingDetails
            // 
            llBuildingDetails.AutoSize = true;
            llBuildingDetails.Font = new Font("Microsoft Sans Serif", 12F);
            llBuildingDetails.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llBuildingDetails.Location = new Point(236, 431);
            llBuildingDetails.Margin = new Padding(4, 0, 4, 0);
            llBuildingDetails.Name = "llBuildingDetails";
            llBuildingDetails.Size = new Size(81, 20);
            llBuildingDetails.TabIndex = 241;
            llBuildingDetails.TabStop = true;
            llBuildingDetails.Text = "تفاصيل المبنى";
            llBuildingDetails.LinkClicked += llBuildingDetails_LinkClicked;
            // 
            // llApartmentDetails
            // 
            llApartmentDetails.AutoSize = true;
            llApartmentDetails.Font = new Font("Microsoft Sans Serif", 12F);
            llApartmentDetails.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llApartmentDetails.Location = new Point(341, 431);
            llApartmentDetails.Margin = new Padding(4, 0, 4, 0);
            llApartmentDetails.Name = "llApartmentDetails";
            llApartmentDetails.Size = new Size(80, 20);
            llApartmentDetails.TabIndex = 240;
            llApartmentDetails.TabStop = true;
            llApartmentDetails.Text = "تفاصيل الشقة";
            llApartmentDetails.LinkClicked += llApartmentDetails_LinkClicked;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.WhiteSmoke;
            groupBox1.Controls.Add(lblDepositSettlementDate);
            groupBox1.Controls.Add(lblReturnDate);
            groupBox1.Controls.Add(lblDeliveryDate);
            groupBox1.Controls.Add(label22);
            groupBox1.Controls.Add(label24);
            groupBox1.Controls.Add(lblActualTerminationDate);
            groupBox1.Controls.Add(label23);
            groupBox1.Controls.Add(asdasd);
            groupBox1.Location = new Point(13, 308);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(735, 87);
            groupBox1.TabIndex = 242;
            groupBox1.TabStop = false;
            groupBox1.Text = "الحالات";
            // 
            // lblDepositSettlementDate
            // 
            lblDepositSettlementDate.AutoSize = true;
            lblDepositSettlementDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDepositSettlementDate.ForeColor = Color.Green;
            lblDepositSettlementDate.Location = new Point(68, 49);
            lblDepositSettlementDate.Margin = new Padding(4, 0, 4, 0);
            lblDepositSettlementDate.Name = "lblDepositSettlementDate";
            lblDepositSettlementDate.Size = new Size(70, 20);
            lblDepositSettlementDate.TabIndex = 219;
            lblDepositSettlementDate.Text = "اسم المبنى";
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReturnDate.ForeColor = Color.Green;
            lblReturnDate.Location = new Point(256, 49);
            lblReturnDate.Margin = new Padding(4, 0, 4, 0);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(70, 20);
            lblReturnDate.TabIndex = 220;
            lblReturnDate.Text = "اسم المبنى";
            // 
            // lblDeliveryDate
            // 
            lblDeliveryDate.AutoSize = true;
            lblDeliveryDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeliveryDate.ForeColor = Color.Green;
            lblDeliveryDate.Location = new Point(618, 49);
            lblDeliveryDate.Margin = new Padding(4, 0, 4, 0);
            lblDeliveryDate.Name = "lblDeliveryDate";
            lblDeliveryDate.Size = new Size(70, 20);
            lblDeliveryDate.TabIndex = 218;
            lblDeliveryDate.Text = "اسم المبنى";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(213, 19);
            label22.Margin = new Padding(4, 0, 4, 0);
            label22.Name = "label22";
            label22.Size = new Size(156, 20);
            label22.TabIndex = 217;
            label22.Text = "تاريخ الاستلام من العميل";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label24.Location = new Point(39, 19);
            label24.Margin = new Padding(4, 0, 4, 0);
            label24.Name = "label24";
            label24.Size = new Size(128, 20);
            label24.TabIndex = 216;
            label24.Text = "تاريخ تسوية التأمين";
            // 
            // lblActualTerminationDate
            // 
            lblActualTerminationDate.AutoSize = true;
            lblActualTerminationDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblActualTerminationDate.ForeColor = Color.Green;
            lblActualTerminationDate.Location = new Point(444, 49);
            lblActualTerminationDate.Margin = new Padding(4, 0, 4, 0);
            lblActualTerminationDate.Name = "lblActualTerminationDate";
            lblActualTerminationDate.Size = new Size(70, 20);
            lblActualTerminationDate.TabIndex = 214;
            lblActualTerminationDate.Text = "اسم المبنى";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.Location = new Point(590, 19);
            label23.Margin = new Padding(4, 0, 4, 0);
            label23.Name = "label23";
            label23.Size = new Size(127, 20);
            label23.TabIndex = 215;
            label23.Text = "تاريخ التسليم للعميل";
            // 
            // asdasd
            // 
            asdasd.AutoSize = true;
            asdasd.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            asdasd.Location = new Point(415, 19);
            asdasd.Margin = new Padding(4, 0, 4, 0);
            asdasd.Name = "asdasd";
            asdasd.Size = new Size(129, 20);
            asdasd.TabIndex = 213;
            asdasd.Text = "تاريخ الإنهاء المبكر";
            // 
            // frmRentalContractDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(765, 871);
            Controls.Add(groupBox1);
            Controls.Add(llBuildingDetails);
            Controls.Add(llApartmentDetails);
            Controls.Add(lblNotes);
            Controls.Add(dgvRentalInstallments);
            Controls.Add(lblInstallments);
            Controls.Add(btnExportExcel);
            Controls.Add(btnRefresh);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblCount);
            Controls.Add(label1);
            Controls.Add(llReciepts);
            Controls.Add(btnClose);
            Controls.Add(lblTitle);
            Name = "frmRentalContractDetails";
            Text = "frmRentalContractDetails";
            Load += frmRentalContractDetails_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRentalInstallments).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvRentalInstallments;
        private Label lblInstallments;
        private Button btnExportExcel;
        private Button btnRefresh;
        private Panel panel2;
        private Label lblRentAmount;
        private Label lblRemaining;
        private Label label9;
        private Label label10;
        private Label lblTotalPaid;
        private Label label12;
        private Panel panel1;
        private Label lblRentalContractStatus;
        private Label lblContractDate;
        private Label lblApartmentNumber;
        private Label label13;
        private Label label4;
        private Label asdsdad;
        private Label lblCustomerName;
        private Label label3;
        private Label lblCount;
        private Label label1;
        private LinkLabel llReciepts;
        private Button btnClose;
        private Label lblTitle;
        private Label label5;
        private Label lblTotalDueAmount;
        private Label lblDurationMonths;
        private Label label7;
        private Label lblNotes;
        private Label lblStartDate;
        private Label label8;
        private Label lblEndDate;
        private Label label11;
        private Label label6;
        private Label lblDepositAmount;
        private Label label14;
        private Label lblDepositRefundedAmount;
        private LinkLabel llBuildingDetails;
        private LinkLabel llApartmentDetails;
        private GroupBox groupBox1;
        private Label lblDepositSettlementDate;
        private Label lblReturnDate;
        private Label lblDeliveryDate;
        private Label label22;
        private Label label23;
        private Label label24;
        private Label lblActualTerminationDate;
        private Label asdasd;
        private Label lblBuilidng;
        private Label label16;
    }
}