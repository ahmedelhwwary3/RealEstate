namespace RealEstate.Contracts
{
    partial class frmSaleContractDetails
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
            panel1 = new Panel();
            lblPaymentType = new Label();
            lblContractDate = new Label();
            lblApartment = new Label();
            label13 = new Label();
            label4 = new Label();
            label2 = new Label();
            lblCustomerName = new Label();
            label3 = new Label();
            lblCount = new Label();
            label1 = new Label();
            llReciepts = new LinkLabel();
            btnClose = new Button();
            lblTitle = new Label();
            panel2 = new Panel();
            lblContractAmount = new Label();
            lblRemaining = new Label();
            label9 = new Label();
            label10 = new Label();
            lblTotalPaid = new Label();
            label12 = new Label();
            dgvSaleInstallments = new DataGridView();
            lblInstallments = new Label();
            btnExportExcel = new Button();
            btnRefresh = new Button();
            llApartmentDetails = new LinkLabel();
            llBuildingDetails = new LinkLabel();
            lblBuilding = new Label();
            label6 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSaleInstallments).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblBuilding);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(lblContractDate);
            panel1.Controls.Add(lblApartment);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblCustomerName);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(406, 76);
            panel1.Name = "panel1";
            panel1.Size = new Size(348, 233);
            panel1.TabIndex = 222;
            // 
            // lblPaymentType
            // 
            lblPaymentType.AutoSize = true;
            lblPaymentType.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaymentType.ForeColor = Color.Green;
            lblPaymentType.Location = new Point(63, 18);
            lblPaymentType.Margin = new Padding(4, 0, 4, 0);
            lblPaymentType.Name = "lblPaymentType";
            lblPaymentType.Size = new Size(70, 20);
            lblPaymentType.TabIndex = 212;
            lblPaymentType.Text = "اسم المبنى";
            // 
            // lblContractDate
            // 
            lblContractDate.AutoSize = true;
            lblContractDate.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContractDate.ForeColor = Color.Green;
            lblContractDate.Location = new Point(59, 189);
            lblContractDate.Margin = new Padding(4, 0, 4, 0);
            lblContractDate.Name = "lblContractDate";
            lblContractDate.Size = new Size(70, 20);
            lblContractDate.TabIndex = 211;
            lblContractDate.Text = "اسم المبنى";
            // 
            // lblApartment
            // 
            lblApartment.AutoSize = true;
            lblApartment.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApartment.ForeColor = Color.Green;
            lblApartment.Location = new Point(59, 75);
            lblApartment.Margin = new Padding(4, 0, 4, 0);
            lblApartment.Name = "lblApartment";
            lblApartment.Size = new Size(70, 20);
            lblApartment.TabIndex = 210;
            lblApartment.Text = "اسم المبنى";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(249, 18);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(65, 20);
            label13.TabIndex = 207;
            label13.Text = "نوع الدفع";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(249, 189);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 190;
            label4.Text = "تاريخ العقد";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(283, 75);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 189;
            label2.Text = "الشقة";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomerName.ForeColor = Color.Green;
            lblCustomerName.Location = new Point(59, 18);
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
            label3.Location = new Point(254, 18);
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
            lblCount.Location = new Point(123, 755);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(36, 20);
            lblCount.TabIndex = 221;
            lblCount.Text = "???";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 755);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 220;
            label1.Text = "الإجمالي";
            // 
            // llReciepts
            // 
            llReciepts.AutoSize = true;
            llReciepts.Font = new Font("Microsoft Sans Serif", 12F);
            llReciepts.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llReciepts.Location = new Point(601, 37);
            llReciepts.Margin = new Padding(4, 0, 4, 0);
            llReciepts.Name = "llReciepts";
            llReciepts.Size = new Size(92, 20);
            llReciepts.TabIndex = 0;
            llReciepts.TabStop = true;
            llReciepts.Text = "إيصالات القبض";
            llReciepts.LinkClicked += llReciepts_LinkClicked;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(522, 741);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(161, 48);
            btnClose.TabIndex = 5;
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
            lblTitle.Location = new Point(264, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(226, 39);
            lblTitle.TabIndex = 214;
            lblTitle.Tag = "";
            lblTitle.Text = "تفاصيل عقد البيع";
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblPaymentType);
            panel2.Controls.Add(lblContractAmount);
            panel2.Controls.Add(lblRemaining);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(lblTotalPaid);
            panel2.Controls.Add(label12);
            panel2.Location = new Point(15, 76);
            panel2.Name = "panel2";
            panel2.Size = new Size(348, 233);
            panel2.TabIndex = 223;
            // 
            // lblContractAmount
            // 
            lblContractAmount.AutoSize = true;
            lblContractAmount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContractAmount.ForeColor = Color.Green;
            lblContractAmount.Location = new Point(63, 75);
            lblContractAmount.Margin = new Padding(4, 0, 4, 0);
            lblContractAmount.Name = "lblContractAmount";
            lblContractAmount.Size = new Size(70, 20);
            lblContractAmount.TabIndex = 195;
            lblContractAmount.Text = "اسم المبنى";
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemaining.ForeColor = Color.Red;
            lblRemaining.Location = new Point(63, 189);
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
            label9.Location = new Point(233, 189);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(81, 20);
            label9.TabIndex = 190;
            label9.Text = "المتبقي دفعه";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(217, 132);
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
            lblTotalPaid.Location = new Point(63, 132);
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
            label12.Location = new Point(248, 75);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(66, 20);
            label12.TabIndex = 185;
            label12.Text = "قيمة العقد";
            // 
            // dgvSaleInstallments
            // 
            dgvSaleInstallments.AllowUserToAddRows = false;
            dgvSaleInstallments.AllowUserToDeleteRows = false;
            dgvSaleInstallments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSaleInstallments.Location = new Point(15, 396);
            dgvSaleInstallments.Margin = new Padding(4, 3, 4, 3);
            dgvSaleInstallments.Name = "dgvSaleInstallments";
            dgvSaleInstallments.ReadOnly = true;
            dgvSaleInstallments.Size = new Size(739, 339);
            dgvSaleInstallments.TabIndex = 224;
            dgvSaleInstallments.CellFormatting += dgvSaleInstallments_CellFormatting_1;
            dgvSaleInstallments.DataBindingComplete += dgvSaleInstallments_DataBindingComplete_1;
            // 
            // lblInstallments
            // 
            lblInstallments.AutoSize = true;
            lblInstallments.BackColor = Color.White;
            lblInstallments.Font = new Font("Microsoft Sans Serif", 26.25F);
            lblInstallments.ForeColor = Color.FromArgb(192, 0, 0);
            lblInstallments.Location = new Point(638, 354);
            lblInstallments.Margin = new Padding(4, 0, 4, 0);
            lblInstallments.Name = "lblInstallments";
            lblInstallments.Size = new Size(103, 39);
            lblInstallments.TabIndex = 225;
            lblInstallments.Tag = "MainTitle";
            lblInstallments.Text = "الأقساط";
            // 
            // btnExportExcel
            // 
            btnExportExcel.BackgroundImage = Properties.Resources.excel64;
            btnExportExcel.BackgroundImageLayout = ImageLayout.Center;
            btnExportExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportExcel.Location = new Point(456, 328);
            btnExportExcel.Margin = new Padding(4, 3, 4, 3);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(71, 64);
            btnExportExcel.TabIndex = 4;
            btnExportExcel.TextAlign = ContentAlignment.MiddleRight;
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(536, 329);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 3;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // llApartmentDetails
            // 
            llApartmentDetails.AutoSize = true;
            llApartmentDetails.Font = new Font("Microsoft Sans Serif", 12F);
            llApartmentDetails.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llApartmentDetails.Location = new Point(343, 354);
            llApartmentDetails.Margin = new Padding(4, 0, 4, 0);
            llApartmentDetails.Name = "llApartmentDetails";
            llApartmentDetails.Size = new Size(80, 20);
            llApartmentDetails.TabIndex = 1;
            llApartmentDetails.TabStop = true;
            llApartmentDetails.Text = "تفاصيل الشقة";
            llApartmentDetails.LinkClicked += llApartmentDetails_LinkClicked;
            // 
            // llBuildingDetails
            // 
            llBuildingDetails.AutoSize = true;
            llBuildingDetails.Font = new Font("Microsoft Sans Serif", 12F);
            llBuildingDetails.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llBuildingDetails.Location = new Point(238, 354);
            llBuildingDetails.Margin = new Padding(4, 0, 4, 0);
            llBuildingDetails.Name = "llBuildingDetails";
            llBuildingDetails.Size = new Size(81, 20);
            llBuildingDetails.TabIndex = 2;
            llBuildingDetails.TabStop = true;
            llBuildingDetails.Text = "تفاصيل المبنى";
            llBuildingDetails.LinkClicked += llBuildingDetails_LinkClicked;
            // 
            // lblBuilding
            // 
            lblBuilding.AutoSize = true;
            lblBuilding.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuilding.ForeColor = Color.Green;
            lblBuilding.Location = new Point(59, 132);
            lblBuilding.Margin = new Padding(4, 0, 4, 0);
            lblBuilding.Name = "lblBuilding";
            lblBuilding.Size = new Size(70, 20);
            lblBuilding.TabIndex = 213;
            lblBuilding.Text = "اسم المبنى";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(281, 132);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 212;
            label6.Text = "المبنى";
            // 
            // frmSaleContractDetails
            // 
            AcceptButton = btnRefresh;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(765, 795);
            Controls.Add(llBuildingDetails);
            Controls.Add(llApartmentDetails);
            Controls.Add(dgvSaleInstallments);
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
            Name = "frmSaleContractDetails";
            Text = "frmContractDetails";
            Load += frmContractDetails_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSaleInstallments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;  
        private Label label13;
        private Label label14;  
        private Label label4;
        private Label label2;
        private Label lblCustomerName;
        private Label label3;
        private Label lblCount;
        private Label label1;
        private LinkLabel llReciepts;
        private Button btnClose;
        private Label lblTitle;
        private Panel panel2;
        private Label lblContractAmount;
        private Label lblRemaining;
        private Label label9;
        private Label label10;
        private Label lblTotalPaid;
        private Label label12;
        private Label lblPaymentType;
        private Label lblContractDate;
        private Label lblApartment;
        private DataGridView dgvSaleInstallments;
        private Label lblInstallments;
        private Button btnExportExcel;
        private Button btnRefresh;
        private LinkLabel llApartmentDetails;
        private LinkLabel llBuildingDetails;
        private Label lblBuilding;
        private Label label6;
    }
}