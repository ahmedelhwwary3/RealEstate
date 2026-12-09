namespace RealEstate.Dashboards
{
    partial class frmPurchasesDashboard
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
            label2 = new Label();
            btnRefresh = new Button();
            label1 = new Label();
            label3 = new Label();
            lblTotalSuppliersCount = new Label();
            label12 = new Label();
            lbluUnpaidInvoicesCount = new Panel();
            label10 = new Label();
            lblOutstandingPurchaseBalances = new Label();
            label8 = new Label();
            lblTotalSupplierPaymentsValue = new Label();
            panel1 = new Panel();
            lblAvailableStock = new Label();
            label14 = new Label();
            lblTotalItemsCount = new Label();
            label16 = new Label();
            llPurchasesManagement = new LinkLabel();
            llSuppliersPaymentsManagement = new LinkLabel();
            llSuppliersManagement = new LinkLabel();
            llItemsManagement = new LinkLabel();
            llInventoryStockManagement = new LinkLabel();
            llMaterialIssueManagement = new LinkLabel();
            btnClose = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel20 = new Panel();
            label6 = new Label();
            panel19 = new Panel();
            label7 = new Label();
            panel18 = new Panel();
            label11 = new Label();
            panel17 = new Panel();
            panel31 = new Panel();
            lblPaidInvoicesPercent = new Label();
            panel30 = new Panel();
            lblUnpaidInvoicesPercent = new Label();
            panel29 = new Panel();
            lblPartiallyPaidInvoicesPercent = new Label();
            panel26 = new Panel();
            lblTotalPurchaseInvoicesPercent = new Label();
            panel13 = new Panel();
            label13 = new Label();
            panel15 = new Panel();
            lblPaidInvoicesValue = new Label();
            panel14 = new Panel();
            lblPaidInvoicesCount = new Label();
            panel11 = new Panel();
            lblUnpaidInvoicesValue = new Label();
            panel10 = new Panel();
            lblUnpaidInvoicesCount = new Label();
            panel9 = new Panel();
            label18 = new Label();
            panel6 = new Panel();
            lblPartiallyPaidInvoicesValue = new Label();
            panel5 = new Panel();
            lblTotalPurchaseInvoicesValue = new Label();
            panel4 = new Panel();
            lblPartiallyPaidInvoicesCount = new Label();
            panel3 = new Panel();
            lblTotalPurchaseInvoicesCount = new Label();
            panel2 = new Panel();
            label4 = new Label();
            panel8 = new Panel();
            label17 = new Label();
            panel12 = new Panel();
            panel16 = new Panel();
            lbluUnpaidInvoicesCount.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel20.SuspendLayout();
            panel19.SuspendLayout();
            panel18.SuspendLayout();
            panel31.SuspendLayout();
            panel30.SuspendLayout();
            panel29.SuspendLayout();
            panel26.SuspendLayout();
            panel13.SuspendLayout();
            panel15.SuspendLayout();
            panel14.SuspendLayout();
            panel11.SuspendLayout();
            panel10.SuspendLayout();
            panel9.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel8.SuspendLayout();
            panel12.SuspendLayout();
            panel16.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(192, 0, 0);
            label2.Location = new Point(372, 9);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(238, 39);
            label2.TabIndex = 31;
            label2.Tag = "MainTitle";
            label2.Text = "ملخص المشتريات";
            // 
            // btnRefresh
            // 
            btnRefresh.AllowDrop = true;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(772, 60);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(71, 64);
            btnRefresh.TabIndex = 33;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.White;
            label1.Font = new Font("Microsoft Sans Serif", 26.25F);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(749, 7);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(170, 39);
            label1.TabIndex = 124;
            label1.Tag = " ";
            label1.Text = "فواتير الشراء";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("Microsoft Sans Serif", 26.25F);
            label3.ForeColor = Color.FromArgb(192, 0, 0);
            label3.Location = new Point(795, 5);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(117, 39);
            label3.TabIndex = 125;
            label3.Tag = " ";
            label3.Text = "المخزون";
            // 
            // lblTotalSuppliersCount
            // 
            lblTotalSuppliersCount.AutoSize = true;
            lblTotalSuppliersCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalSuppliersCount.ForeColor = Color.Red;
            lblTotalSuppliersCount.Location = new Point(67, 50);
            lblTotalSuppliersCount.Margin = new Padding(4, 0, 4, 0);
            lblTotalSuppliersCount.Name = "lblTotalSuppliersCount";
            lblTotalSuppliersCount.Size = new Size(43, 20);
            lblTotalSuppliersCount.TabIndex = 151;
            lblTotalSuppliersCount.Text = "القيمة";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(67, 19);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(131, 20);
            label12.TabIndex = 150;
            label12.Text = "إجمالي عدد الموردين";
            // 
            // lbluUnpaidInvoicesCount
            // 
            lbluUnpaidInvoicesCount.BackColor = Color.WhiteSmoke;
            lbluUnpaidInvoicesCount.BorderStyle = BorderStyle.FixedSingle;
            lbluUnpaidInvoicesCount.Controls.Add(lblTotalSuppliersCount);
            lbluUnpaidInvoicesCount.Controls.Add(label10);
            lbluUnpaidInvoicesCount.Controls.Add(label12);
            lbluUnpaidInvoicesCount.Controls.Add(lblOutstandingPurchaseBalances);
            lbluUnpaidInvoicesCount.Controls.Add(label8);
            lbluUnpaidInvoicesCount.Controls.Add(lblTotalSupplierPaymentsValue);
            lbluUnpaidInvoicesCount.Dock = DockStyle.Bottom;
            lbluUnpaidInvoicesCount.Location = new Point(0, 49);
            lbluUnpaidInvoicesCount.Name = "lbluUnpaidInvoicesCount";
            lbluUnpaidInvoicesCount.Size = new Size(923, 95);
            lbluUnpaidInvoicesCount.TabIndex = 132;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(343, 19);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(204, 20);
            label10.TabIndex = 160;
            label10.Text = "إجمالي المبالغ المستحقة للموردين";
            // 
            // lblOutstandingPurchaseBalances
            // 
            lblOutstandingPurchaseBalances.AutoSize = true;
            lblOutstandingPurchaseBalances.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOutstandingPurchaseBalances.ForeColor = Color.Red;
            lblOutstandingPurchaseBalances.Location = new Point(343, 50);
            lblOutstandingPurchaseBalances.Margin = new Padding(4, 0, 4, 0);
            lblOutstandingPurchaseBalances.Name = "lblOutstandingPurchaseBalances";
            lblOutstandingPurchaseBalances.Size = new Size(43, 20);
            lblOutstandingPurchaseBalances.TabIndex = 161;
            lblOutstandingPurchaseBalances.Text = "القيمة";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(692, 19);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(169, 20);
            label8.TabIndex = 144;
            label8.Text = "إجمالي المدفوعات للموردين";
            // 
            // lblTotalSupplierPaymentsValue
            // 
            lblTotalSupplierPaymentsValue.AutoSize = true;
            lblTotalSupplierPaymentsValue.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalSupplierPaymentsValue.ForeColor = Color.Red;
            lblTotalSupplierPaymentsValue.Location = new Point(692, 50);
            lblTotalSupplierPaymentsValue.Margin = new Padding(4, 0, 4, 0);
            lblTotalSupplierPaymentsValue.Name = "lblTotalSupplierPaymentsValue";
            lblTotalSupplierPaymentsValue.Size = new Size(43, 20);
            lblTotalSupplierPaymentsValue.TabIndex = 148;
            lblTotalSupplierPaymentsValue.Text = "القيمة";
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblAvailableStock);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(lblTotalItemsCount);
            panel1.Controls.Add(label16);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 46);
            panel1.Name = "panel1";
            panel1.Size = new Size(923, 77);
            panel1.TabIndex = 133;
            // 
            // lblAvailableStock
            // 
            lblAvailableStock.AutoSize = true;
            lblAvailableStock.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailableStock.ForeColor = Color.Red;
            lblAvailableStock.Location = new Point(208, 38);
            lblAvailableStock.Margin = new Padding(4, 0, 4, 0);
            lblAvailableStock.Name = "lblAvailableStock";
            lblAvailableStock.Size = new Size(43, 20);
            lblAvailableStock.TabIndex = 149;
            lblAvailableStock.Text = "القيمة";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(582, 10);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(133, 20);
            label14.TabIndex = 144;
            label14.Text = "إجمالي عدد الأصناف";
            // 
            // lblTotalItemsCount
            // 
            lblTotalItemsCount.AutoSize = true;
            lblTotalItemsCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalItemsCount.ForeColor = Color.Red;
            lblTotalItemsCount.Location = new Point(582, 38);
            lblTotalItemsCount.Margin = new Padding(4, 0, 4, 0);
            lblTotalItemsCount.Name = "lblTotalItemsCount";
            lblTotalItemsCount.Size = new Size(43, 20);
            lblTotalItemsCount.TabIndex = 148;
            lblTotalItemsCount.Text = "القيمة";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(208, 10);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(204, 20);
            label16.TabIndex = 145;
            label16.Text = "إجمالي الكميات المتاحة بالمخزون";
            // 
            // llPurchasesManagement
            // 
            llPurchasesManagement.AutoSize = true;
            llPurchasesManagement.Font = new Font("Microsoft Sans Serif", 12F);
            llPurchasesManagement.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llPurchasesManagement.Location = new Point(647, 23);
            llPurchasesManagement.Margin = new Padding(4, 0, 4, 0);
            llPurchasesManagement.Name = "llPurchasesManagement";
            llPurchasesManagement.Size = new Size(78, 20);
            llPurchasesManagement.TabIndex = 143;
            llPurchasesManagement.TabStop = true;
            llPurchasesManagement.Text = "إدارة الفواتير";
            llPurchasesManagement.LinkClicked += llfrmPurchaseInvoices_LinkClicked;
            // 
            // llSuppliersPaymentsManagement
            // 
            llSuppliersPaymentsManagement.AutoSize = true;
            llSuppliersPaymentsManagement.Font = new Font("Microsoft Sans Serif", 12F);
            llSuppliersPaymentsManagement.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llSuppliersPaymentsManagement.Location = new Point(519, 23);
            llSuppliersPaymentsManagement.Margin = new Padding(4, 0, 4, 0);
            llSuppliersPaymentsManagement.Name = "llSuppliersPaymentsManagement";
            llSuppliersPaymentsManagement.Size = new Size(101, 20);
            llSuppliersPaymentsManagement.TabIndex = 144;
            llSuppliersPaymentsManagement.TabStop = true;
            llSuppliersPaymentsManagement.Text = "مدفوعات الموردين";
            llSuppliersPaymentsManagement.LinkClicked += llSuppliersPaymentsManagement_LinkClicked;
            // 
            // llSuppliersManagement
            // 
            llSuppliersManagement.AutoSize = true;
            llSuppliersManagement.Font = new Font("Microsoft Sans Serif", 12F);
            llSuppliersManagement.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llSuppliersManagement.Location = new Point(409, 23);
            llSuppliersManagement.Margin = new Padding(4, 0, 4, 0);
            llSuppliersManagement.Name = "llSuppliersManagement";
            llSuppliersManagement.Size = new Size(83, 20);
            llSuppliersManagement.TabIndex = 145;
            llSuppliersManagement.TabStop = true;
            llSuppliersManagement.Text = "إدارة الموردين";
            llSuppliersManagement.LinkClicked += llSuppliersManagement_LinkClicked;
            // 
            // llItemsManagement
            // 
            llItemsManagement.AutoSize = true;
            llItemsManagement.Font = new Font("Microsoft Sans Serif", 12F);
            llItemsManagement.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llItemsManagement.Location = new Point(576, 14);
            llItemsManagement.Margin = new Padding(4, 0, 4, 0);
            llItemsManagement.Name = "llItemsManagement";
            llItemsManagement.Size = new Size(91, 20);
            llItemsManagement.TabIndex = 146;
            llItemsManagement.TabStop = true;
            llItemsManagement.Text = "إدارة االأصناف";
            llItemsManagement.LinkClicked += llItemsManagement_LinkClicked;
            // 
            // llInventoryStockManagement
            // 
            llInventoryStockManagement.AutoSize = true;
            llInventoryStockManagement.Font = new Font("Microsoft Sans Serif", 12F);
            llInventoryStockManagement.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llInventoryStockManagement.Location = new Point(696, 14);
            llInventoryStockManagement.Margin = new Padding(4, 0, 4, 0);
            llInventoryStockManagement.Name = "llInventoryStockManagement";
            llInventoryStockManagement.Size = new Size(82, 20);
            llInventoryStockManagement.TabIndex = 147;
            llInventoryStockManagement.TabStop = true;
            llInventoryStockManagement.Text = "إدارة المخزون";
            llInventoryStockManagement.LinkClicked += llInventoryStockManagement_LinkClicked;
            // 
            // llMaterialIssueManagement
            // 
            llMaterialIssueManagement.AutoSize = true;
            llMaterialIssueManagement.Font = new Font("Microsoft Sans Serif", 12F);
            llMaterialIssueManagement.LinkBehavior = LinkBehavior.AlwaysUnderline;
            llMaterialIssueManagement.Location = new Point(441, 14);
            llMaterialIssueManagement.Margin = new Padding(4, 0, 4, 0);
            llMaterialIssueManagement.Name = "llMaterialIssueManagement";
            llMaterialIssueManagement.Size = new Size(106, 20);
            llMaterialIssueManagement.TabIndex = 148;
            llMaterialIssueManagement.TabStop = true;
            llMaterialIssueManagement.Text = "إدارة صرف المواد";
            llMaterialIssueManagement.LinkClicked += llMaterialIssueManagement_LinkClicked;
            // 
            // btnClose
            // 
            btnClose.BackgroundImage = Properties.Resources.Close_32;
            btnClose.BackgroundImageLayout = ImageLayout.Center;
            btnClose.Location = new Point(770, 610);
            btnClose.Margin = new Padding(4, 3, 4, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(133, 54);
            btnClose.TabIndex = 149;
            btnClose.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.InsetDouble;
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tableLayoutPanel1.Controls.Add(panel20, 4, 3);
            tableLayoutPanel1.Controls.Add(panel19, 4, 2);
            tableLayoutPanel1.Controls.Add(panel18, 4, 1);
            tableLayoutPanel1.Controls.Add(panel17, 4, 0);
            tableLayoutPanel1.Controls.Add(panel31, 3, 3);
            tableLayoutPanel1.Controls.Add(panel30, 2, 3);
            tableLayoutPanel1.Controls.Add(panel29, 1, 3);
            tableLayoutPanel1.Controls.Add(panel26, 0, 3);
            tableLayoutPanel1.Controls.Add(panel13, 3, 0);
            tableLayoutPanel1.Controls.Add(panel15, 3, 2);
            tableLayoutPanel1.Controls.Add(panel14, 3, 1);
            tableLayoutPanel1.Controls.Add(panel11, 2, 2);
            tableLayoutPanel1.Controls.Add(panel10, 2, 1);
            tableLayoutPanel1.Controls.Add(panel9, 2, 0);
            tableLayoutPanel1.Controls.Add(panel6, 1, 2);
            tableLayoutPanel1.Controls.Add(panel5, 0, 2);
            tableLayoutPanel1.Controls.Add(panel4, 1, 1);
            tableLayoutPanel1.Controls.Add(panel3, 0, 1);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(panel8, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 144);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(923, 178);
            tableLayoutPanel1.TabIndex = 150;
            // 
            // panel20
            // 
            panel20.Controls.Add(label6);
            panel20.Dock = DockStyle.Fill;
            panel20.Location = new Point(770, 135);
            panel20.Name = "panel20";
            panel20.Size = new Size(147, 37);
            panel20.TabIndex = 23;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(23, 8);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(100, 20);
            label6.TabIndex = 108;
            label6.Text = "النسبة للإجمالي";
            // 
            // panel19
            // 
            panel19.Controls.Add(label7);
            panel19.Dock = DockStyle.Fill;
            panel19.Location = new Point(770, 92);
            panel19.Name = "panel19";
            panel19.Size = new Size(147, 34);
            panel19.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(31, 7);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(85, 20);
            label7.TabIndex = 115;
            label7.Text = "قيمة الفواتير";
            // 
            // panel18
            // 
            panel18.Controls.Add(label11);
            panel18.Dock = DockStyle.Fill;
            panel18.Location = new Point(770, 49);
            panel18.Name = "panel18";
            panel18.Size = new Size(147, 34);
            panel18.TabIndex = 21;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(32, 7);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(82, 20);
            label11.TabIndex = 107;
            label11.Text = "عدد الفواتير";
            // 
            // panel17
            // 
            panel17.Dock = DockStyle.Fill;
            panel17.Location = new Point(770, 6);
            panel17.Name = "panel17";
            panel17.Size = new Size(147, 34);
            panel17.TabIndex = 20;
            // 
            // panel31
            // 
            panel31.Controls.Add(lblPaidInvoicesPercent);
            panel31.Dock = DockStyle.Fill;
            panel31.Location = new Point(579, 135);
            panel31.Name = "panel31";
            panel31.Size = new Size(182, 37);
            panel31.TabIndex = 19;
            // 
            // lblPaidInvoicesPercent
            // 
            lblPaidInvoicesPercent.AutoSize = true;
            lblPaidInvoicesPercent.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaidInvoicesPercent.ForeColor = Color.Green;
            lblPaidInvoicesPercent.Location = new Point(70, 8);
            lblPaidInvoicesPercent.Margin = new Padding(4, 0, 4, 0);
            lblPaidInvoicesPercent.Name = "lblPaidInvoicesPercent";
            lblPaidInvoicesPercent.Size = new Size(43, 20);
            lblPaidInvoicesPercent.TabIndex = 108;
            lblPaidInvoicesPercent.Text = "القيمة";
            // 
            // panel30
            // 
            panel30.Controls.Add(lblUnpaidInvoicesPercent);
            panel30.Dock = DockStyle.Fill;
            panel30.Location = new Point(388, 135);
            panel30.Name = "panel30";
            panel30.Size = new Size(182, 37);
            panel30.TabIndex = 18;
            // 
            // lblUnpaidInvoicesPercent
            // 
            lblUnpaidInvoicesPercent.AutoSize = true;
            lblUnpaidInvoicesPercent.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnpaidInvoicesPercent.ForeColor = Color.Green;
            lblUnpaidInvoicesPercent.Location = new Point(70, 8);
            lblUnpaidInvoicesPercent.Margin = new Padding(4, 0, 4, 0);
            lblUnpaidInvoicesPercent.Name = "lblUnpaidInvoicesPercent";
            lblUnpaidInvoicesPercent.Size = new Size(43, 20);
            lblUnpaidInvoicesPercent.TabIndex = 108;
            lblUnpaidInvoicesPercent.Text = "القيمة";
            // 
            // panel29
            // 
            panel29.Controls.Add(lblPartiallyPaidInvoicesPercent);
            panel29.Dock = DockStyle.Fill;
            panel29.Location = new Point(197, 135);
            panel29.Name = "panel29";
            panel29.Size = new Size(182, 37);
            panel29.TabIndex = 17;
            // 
            // lblPartiallyPaidInvoicesPercent
            // 
            lblPartiallyPaidInvoicesPercent.AutoSize = true;
            lblPartiallyPaidInvoicesPercent.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPartiallyPaidInvoicesPercent.ForeColor = Color.Green;
            lblPartiallyPaidInvoicesPercent.Location = new Point(70, 8);
            lblPartiallyPaidInvoicesPercent.Margin = new Padding(4, 0, 4, 0);
            lblPartiallyPaidInvoicesPercent.Name = "lblPartiallyPaidInvoicesPercent";
            lblPartiallyPaidInvoicesPercent.Size = new Size(43, 20);
            lblPartiallyPaidInvoicesPercent.TabIndex = 108;
            lblPartiallyPaidInvoicesPercent.Text = "القيمة";
            // 
            // panel26
            // 
            panel26.Controls.Add(lblTotalPurchaseInvoicesPercent);
            panel26.Dock = DockStyle.Fill;
            panel26.Location = new Point(6, 135);
            panel26.Name = "panel26";
            panel26.Size = new Size(182, 37);
            panel26.TabIndex = 16;
            // 
            // lblTotalPurchaseInvoicesPercent
            // 
            lblTotalPurchaseInvoicesPercent.AutoSize = true;
            lblTotalPurchaseInvoicesPercent.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPurchaseInvoicesPercent.ForeColor = Color.Green;
            lblTotalPurchaseInvoicesPercent.Location = new Point(70, 8);
            lblTotalPurchaseInvoicesPercent.Margin = new Padding(4, 0, 4, 0);
            lblTotalPurchaseInvoicesPercent.Name = "lblTotalPurchaseInvoicesPercent";
            lblTotalPurchaseInvoicesPercent.Size = new Size(43, 20);
            lblTotalPurchaseInvoicesPercent.TabIndex = 109;
            lblTotalPurchaseInvoicesPercent.Text = "القيمة";
            // 
            // panel13
            // 
            panel13.Controls.Add(label13);
            panel13.Dock = DockStyle.Fill;
            panel13.Location = new Point(579, 6);
            panel13.Name = "panel13";
            panel13.Size = new Size(182, 34);
            panel13.TabIndex = 15;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(38, 7);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(106, 20);
            label13.TabIndex = 108;
            label13.Text = "المدفوعة بالكامل";
            // 
            // panel15
            // 
            panel15.Controls.Add(lblPaidInvoicesValue);
            panel15.Dock = DockStyle.Fill;
            panel15.Location = new Point(579, 92);
            panel15.Name = "panel15";
            panel15.Size = new Size(182, 34);
            panel15.TabIndex = 14;
            // 
            // lblPaidInvoicesValue
            // 
            lblPaidInvoicesValue.AutoSize = true;
            lblPaidInvoicesValue.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaidInvoicesValue.ForeColor = Color.Green;
            lblPaidInvoicesValue.Location = new Point(70, 7);
            lblPaidInvoicesValue.Margin = new Padding(4, 0, 4, 0);
            lblPaidInvoicesValue.Name = "lblPaidInvoicesValue";
            lblPaidInvoicesValue.Size = new Size(43, 20);
            lblPaidInvoicesValue.TabIndex = 108;
            lblPaidInvoicesValue.Text = "القيمة";
            // 
            // panel14
            // 
            panel14.Controls.Add(lblPaidInvoicesCount);
            panel14.Dock = DockStyle.Fill;
            panel14.Location = new Point(579, 49);
            panel14.Name = "panel14";
            panel14.Size = new Size(182, 34);
            panel14.TabIndex = 13;
            // 
            // lblPaidInvoicesCount
            // 
            lblPaidInvoicesCount.AutoSize = true;
            lblPaidInvoicesCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaidInvoicesCount.ForeColor = Color.Green;
            lblPaidInvoicesCount.Location = new Point(70, 7);
            lblPaidInvoicesCount.Margin = new Padding(4, 0, 4, 0);
            lblPaidInvoicesCount.Name = "lblPaidInvoicesCount";
            lblPaidInvoicesCount.Size = new Size(43, 20);
            lblPaidInvoicesCount.TabIndex = 107;
            lblPaidInvoicesCount.Text = "القيمة";
            // 
            // panel11
            // 
            panel11.Controls.Add(lblUnpaidInvoicesValue);
            panel11.Dock = DockStyle.Fill;
            panel11.Location = new Point(388, 92);
            panel11.Name = "panel11";
            panel11.Size = new Size(182, 34);
            panel11.TabIndex = 10;
            // 
            // lblUnpaidInvoicesValue
            // 
            lblUnpaidInvoicesValue.AutoSize = true;
            lblUnpaidInvoicesValue.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnpaidInvoicesValue.ForeColor = Color.Green;
            lblUnpaidInvoicesValue.Location = new Point(70, 7);
            lblUnpaidInvoicesValue.Margin = new Padding(4, 0, 4, 0);
            lblUnpaidInvoicesValue.Name = "lblUnpaidInvoicesValue";
            lblUnpaidInvoicesValue.Size = new Size(43, 20);
            lblUnpaidInvoicesValue.TabIndex = 109;
            lblUnpaidInvoicesValue.Text = "القيمة";
            // 
            // panel10
            // 
            panel10.Controls.Add(lblUnpaidInvoicesCount);
            panel10.Dock = DockStyle.Fill;
            panel10.Location = new Point(388, 49);
            panel10.Name = "panel10";
            panel10.Size = new Size(182, 34);
            panel10.TabIndex = 9;
            // 
            // lblUnpaidInvoicesCount
            // 
            lblUnpaidInvoicesCount.AutoSize = true;
            lblUnpaidInvoicesCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnpaidInvoicesCount.ForeColor = Color.Green;
            lblUnpaidInvoicesCount.Location = new Point(70, 7);
            lblUnpaidInvoicesCount.Margin = new Padding(4, 0, 4, 0);
            lblUnpaidInvoicesCount.Name = "lblUnpaidInvoicesCount";
            lblUnpaidInvoicesCount.Size = new Size(43, 20);
            lblUnpaidInvoicesCount.TabIndex = 108;
            lblUnpaidInvoicesCount.Text = "القيمة";
            // 
            // panel9
            // 
            panel9.Controls.Add(label18);
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(388, 6);
            panel9.Name = "panel9";
            panel9.Size = new Size(182, 34);
            panel9.TabIndex = 8;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(47, 7);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(88, 20);
            label18.TabIndex = 108;
            label18.Text = "غير المدفوعة";
            // 
            // panel6
            // 
            panel6.Controls.Add(lblPartiallyPaidInvoicesValue);
            panel6.Dock = DockStyle.Fill;
            panel6.Location = new Point(197, 92);
            panel6.Name = "panel6";
            panel6.Size = new Size(182, 34);
            panel6.TabIndex = 5;
            // 
            // lblPartiallyPaidInvoicesValue
            // 
            lblPartiallyPaidInvoicesValue.AutoSize = true;
            lblPartiallyPaidInvoicesValue.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPartiallyPaidInvoicesValue.ForeColor = Color.Green;
            lblPartiallyPaidInvoicesValue.Location = new Point(70, 7);
            lblPartiallyPaidInvoicesValue.Margin = new Padding(4, 0, 4, 0);
            lblPartiallyPaidInvoicesValue.Name = "lblPartiallyPaidInvoicesValue";
            lblPartiallyPaidInvoicesValue.Size = new Size(43, 20);
            lblPartiallyPaidInvoicesValue.TabIndex = 108;
            lblPartiallyPaidInvoicesValue.Text = "القيمة";
            // 
            // panel5
            // 
            panel5.Controls.Add(lblTotalPurchaseInvoicesValue);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(6, 92);
            panel5.Name = "panel5";
            panel5.Size = new Size(182, 34);
            panel5.TabIndex = 4;
            // 
            // lblTotalPurchaseInvoicesValue
            // 
            lblTotalPurchaseInvoicesValue.AutoSize = true;
            lblTotalPurchaseInvoicesValue.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPurchaseInvoicesValue.ForeColor = Color.Green;
            lblTotalPurchaseInvoicesValue.Location = new Point(70, 7);
            lblTotalPurchaseInvoicesValue.Margin = new Padding(4, 0, 4, 0);
            lblTotalPurchaseInvoicesValue.Name = "lblTotalPurchaseInvoicesValue";
            lblTotalPurchaseInvoicesValue.Size = new Size(43, 20);
            lblTotalPurchaseInvoicesValue.TabIndex = 109;
            lblTotalPurchaseInvoicesValue.Text = "القيمة";
            // 
            // panel4
            // 
            panel4.Controls.Add(lblPartiallyPaidInvoicesCount);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(197, 49);
            panel4.Name = "panel4";
            panel4.Size = new Size(182, 34);
            panel4.TabIndex = 3;
            // 
            // lblPartiallyPaidInvoicesCount
            // 
            lblPartiallyPaidInvoicesCount.AutoSize = true;
            lblPartiallyPaidInvoicesCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPartiallyPaidInvoicesCount.ForeColor = Color.Green;
            lblPartiallyPaidInvoicesCount.Location = new Point(70, 7);
            lblPartiallyPaidInvoicesCount.Margin = new Padding(4, 0, 4, 0);
            lblPartiallyPaidInvoicesCount.Name = "lblPartiallyPaidInvoicesCount";
            lblPartiallyPaidInvoicesCount.Size = new Size(43, 20);
            lblPartiallyPaidInvoicesCount.TabIndex = 108;
            lblPartiallyPaidInvoicesCount.Text = "القيمة";
            // 
            // panel3
            // 
            panel3.Controls.Add(lblTotalPurchaseInvoicesCount);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(6, 49);
            panel3.Name = "panel3";
            panel3.Size = new Size(182, 34);
            panel3.TabIndex = 2;
            // 
            // lblTotalPurchaseInvoicesCount
            // 
            lblTotalPurchaseInvoicesCount.AutoSize = true;
            lblTotalPurchaseInvoicesCount.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPurchaseInvoicesCount.ForeColor = Color.Green;
            lblTotalPurchaseInvoicesCount.Location = new Point(70, 7);
            lblTotalPurchaseInvoicesCount.Margin = new Padding(4, 0, 4, 0);
            lblTotalPurchaseInvoicesCount.Name = "lblTotalPurchaseInvoicesCount";
            lblTotalPurchaseInvoicesCount.Size = new Size(43, 20);
            lblTotalPurchaseInvoicesCount.TabIndex = 109;
            lblTotalPurchaseInvoicesCount.Text = "القيمة";
            // 
            // panel2
            // 
            panel2.Controls.Add(label4);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(6, 6);
            panel2.Name = "panel2";
            panel2.Size = new Size(182, 34);
            panel2.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(62, 7);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 109;
            label4.Text = "الإجمالي";
            // 
            // panel8
            // 
            panel8.Controls.Add(label17);
            panel8.Dock = DockStyle.Fill;
            panel8.Location = new Point(197, 6);
            panel8.Name = "panel8";
            panel8.Size = new Size(182, 34);
            panel8.TabIndex = 0;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(42, 7);
            label17.Margin = new Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new Size(98, 20);
            label17.TabIndex = 107;
            label17.Text = "المدفوعة جزئيًا";
            // 
            // panel12
            // 
            panel12.BorderStyle = BorderStyle.FixedSingle;
            panel12.Controls.Add(lbluUnpaidInvoicesCount);
            panel12.Controls.Add(tableLayoutPanel1);
            panel12.Controls.Add(label1);
            panel12.Controls.Add(llPurchasesManagement);
            panel12.Controls.Add(llSuppliersPaymentsManagement);
            panel12.Controls.Add(llSuppliersManagement);
            panel12.Location = new Point(22, 130);
            panel12.Name = "panel12";
            panel12.Size = new Size(925, 324);
            panel12.TabIndex = 151;
            // 
            // panel16
            // 
            panel16.BorderStyle = BorderStyle.FixedSingle;
            panel16.Controls.Add(panel1);
            panel16.Controls.Add(label3);
            panel16.Controls.Add(llItemsManagement);
            panel16.Controls.Add(llMaterialIssueManagement);
            panel16.Controls.Add(llInventoryStockManagement);
            panel16.Location = new Point(22, 476);
            panel16.Name = "panel16";
            panel16.Size = new Size(925, 125);
            panel16.TabIndex = 152;
            // 
            // frmPurchasesDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(969, 672);
            Controls.Add(panel16);
            Controls.Add(panel12);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(label2);
            Name = "frmPurchasesDashboard";
            Text = "frmPurchasesDashboard";
            Load += frmPurchasesDashboard_Load;
            lbluUnpaidInvoicesCount.ResumeLayout(false);
            lbluUnpaidInvoicesCount.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel20.ResumeLayout(false);
            panel20.PerformLayout();
            panel19.ResumeLayout(false);
            panel19.PerformLayout();
            panel18.ResumeLayout(false);
            panel18.PerformLayout();
            panel31.ResumeLayout(false);
            panel31.PerformLayout();
            panel30.ResumeLayout(false);
            panel30.PerformLayout();
            panel29.ResumeLayout(false);
            panel29.PerformLayout();
            panel26.ResumeLayout(false);
            panel26.PerformLayout();
            panel13.ResumeLayout(false);
            panel13.PerformLayout();
            panel15.ResumeLayout(false);
            panel15.PerformLayout();
            panel14.ResumeLayout(false);
            panel14.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel12.ResumeLayout(false);
            panel12.PerformLayout();
            panel16.ResumeLayout(false);
            panel16.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Button btnRefresh;
        private Label label5;
        private Label label1;
        private Label label3;
        private Panel panel7;
        private Label lblTotalSuppliersCount;
        private Label label12;
        private Panel lbluUnpaidInvoicesCount;
        private Label label8;
        private Label lblTotalSupplierPaymentsValue;
        private Panel panel1;
        private Label label14;
        private Label lblTotalItemsCount;
        private Label label16;
        private Label lblAvailableStock;
        private LinkLabel llPurchasesManagement;
        private LinkLabel llSuppliersPaymentsManagement;
        private LinkLabel llSuppliersManagement;
        private LinkLabel llItemsManagement;
        private LinkLabel llInventoryStockManagement;
        private LinkLabel llMaterialIssueManagement;
        private Button btnClose;
        private Label label10;
        private Label lblOutstandingPurchaseBalances;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel31;
        private Panel panel30;
        private Panel panel29;
        private Panel panel26;
        private Panel panel13;
        private Panel panel15;
        private Panel panel14;
        private Panel panel11;
        private Panel panel10;
        private Panel panel9;
        private Panel panel6;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Panel panel8;
        private Panel panel12;
        private Panel panel16;
        private Panel panel20;
        private Label label6;
        private Panel panel19;
        private Label label7;
        private Panel panel18;
        private Label label11;
        private Panel panel17;
        private Label lblPaidInvoicesPercent;
        private Label lblUnpaidInvoicesPercent;
        private Label lblPartiallyPaidInvoicesPercent;
        private Label lblTotalPurchaseInvoicesPercent;
        private Label label13;
        private Label lblPaidInvoicesValue;
        private Label lblPaidInvoicesCount;
        private Label lblUnpaidInvoicesValue;
        private Label lblUnpaidInvoicesCount;
        private Label label18;
        private Label lblPartiallyPaidInvoicesValue;
        private Label lblTotalPurchaseInvoicesValue;
        private Label lblPartiallyPaidInvoicesCount;
        private Label lblTotalPurchaseInvoicesCount;
        private Label label4;
        private Label label17;
    }
}