namespace RealEstate.Core
{
    partial class frmMain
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
            msNav = new MenuStrip();
            dashboardToolStripMenuItem = new ToolStripMenuItem();
            salesToolStripMenuItem = new ToolStripMenuItem();
            purchasesToolStripMenuItem = new ToolStripMenuItem();
            expensesToolStripMenuItem = new ToolStripMenuItem();
            addExpenseToolStripMenuItem = new ToolStripMenuItem();
            rentalDepositsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripSeparator();
            reportsCenterToolStripMenuItem = new ToolStripMenuItem();
            buildingProfitabilityReportToolStripMenuItem = new ToolStripMenuItem();
            realEstateManagementToolStripMenuItem = new ToolStripMenuItem();
            buildingsToolStripMenuItem = new ToolStripMenuItem();
            addBuildingToolStripMenuItem = new ToolStripMenuItem();
            apartmentManagementToolStripMenuItem = new ToolStripMenuItem();
            addApartmentToolStripMenuItemToolStripMenuItem = new ToolStripMenuItem();
            salesManagementToolStripMenuItem = new ToolStripMenuItem();
            saleContractsToolStripMenuItem = new ToolStripMenuItem();
            allSaleContractsToolStripMenuItem = new ToolStripMenuItem();
            installmentsContractsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem7 = new ToolStripSeparator();
            addSaleContractToolStripMenuItem = new ToolStripMenuItem();
            rentalContractsToolStripMenuItem = new ToolStripMenuItem();
            إدارةعقودالأيجارToolStripMenuItem = new ToolStripMenuItem();
            rentalInstallmentsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            addRentalContractToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripSeparator();
            receiptsToolStripMenuItem = new ToolStripMenuItem();
            materialIssuesToolStripMenuItem = new ToolStripMenuItem();
            purchaseInvoicesAndItemsToolStripMenuItem = new ToolStripMenuItem();
            purchaseInvoicesToolStripMenuItem = new ToolStripMenuItem();
            purchaseItemsToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripSeparator();
            addInvoiceToolStripMenuItem1 = new ToolStripMenuItem();
            supplierPaymentsToolStripMenuItem = new ToolStripMenuItem();
            addPaymentToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripSeparator();
            itemsToolStripMenuItem = new ToolStripMenuItem();
            addItemToolStripMenuItem = new ToolStripMenuItem();
            inventoryStockToolStripMenuItem = new ToolStripMenuItem();
            materialIssueToolStripMenuItem = new ToolStripMenuItem();
            peopleManagementToolStripMenuItem = new ToolStripMenuItem();
            systemManagementToolStripMenuItem = new ToolStripMenuItem();
            usersToolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            companyInformationToolStripMenuItem2 = new ToolStripMenuItem();
            settingsToolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            changePasswordoolStripMenuItem = new ToolStripMenuItem();
            تسجيلخروجToolStripMenuItem = new ToolStripMenuItem();
            exitAppoolStripMenuItem = new ToolStripMenuItem();
            pbLogo = new PictureBox();
            msNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            SuspendLayout();
            // 
            // msNav
            // 
            msNav.BackColor = Color.LightBlue;
            msNav.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            msNav.Items.AddRange(new ToolStripItem[] { dashboardToolStripMenuItem, realEstateManagementToolStripMenuItem, salesManagementToolStripMenuItem, materialIssuesToolStripMenuItem, peopleManagementToolStripMenuItem, systemManagementToolStripMenuItem });
            msNav.Location = new Point(0, 0);
            msNav.Name = "msNav";
            msNav.Padding = new Padding(7, 2, 0, 2);
            msNav.RightToLeft = RightToLeft.Yes;
            msNav.Size = new Size(1382, 72);
            msNav.TabIndex = 25;
            msNav.Text = "menuStrip2";
            // 
            // dashboardToolStripMenuItem
            // 
            dashboardToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salesToolStripMenuItem, purchasesToolStripMenuItem, expensesToolStripMenuItem, rentalDepositsToolStripMenuItem, toolStripMenuItem6, reportsCenterToolStripMenuItem, buildingProfitabilityReportToolStripMenuItem });
            dashboardToolStripMenuItem.Image = Properties.Resources.home;
            dashboardToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            dashboardToolStripMenuItem.Size = new Size(179, 68);
            dashboardToolStripMenuItem.Text = "لوحة التحكم";
            // 
            // salesToolStripMenuItem
            // 
            salesToolStripMenuItem.Image = Properties.Resources.sales32;
            salesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            salesToolStripMenuItem.Name = "salesToolStripMenuItem";
            salesToolStripMenuItem.Size = new Size(246, 38);
            salesToolStripMenuItem.Text = "المبيعات";
            salesToolStripMenuItem.Click += salesToolStripMenuItem_Click;
            // 
            // purchasesToolStripMenuItem
            // 
            purchasesToolStripMenuItem.Image = Properties.Resources.goods;
            purchasesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            purchasesToolStripMenuItem.Name = "purchasesToolStripMenuItem";
            purchasesToolStripMenuItem.Size = new Size(246, 38);
            purchasesToolStripMenuItem.Text = "المشتريات";
            purchasesToolStripMenuItem.Click += purchasesToolStripMenuItem_Click;
            // 
            // expensesToolStripMenuItem
            // 
            expensesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addExpenseToolStripMenuItem });
            expensesToolStripMenuItem.Image = Properties.Resources.expenses32;
            expensesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            expensesToolStripMenuItem.Name = "expensesToolStripMenuItem";
            expensesToolStripMenuItem.Size = new Size(246, 38);
            expensesToolStripMenuItem.Text = "المصروفات";
            expensesToolStripMenuItem.Click += expensesToolStripMenuItem_Click;
            // 
            // addExpenseToolStripMenuItem
            // 
            addExpenseToolStripMenuItem.Name = "addExpenseToolStripMenuItem";
            addExpenseToolStripMenuItem.Size = new Size(201, 30);
            addExpenseToolStripMenuItem.Text = "إضافة مصروف";
            addExpenseToolStripMenuItem.Click += addExpenseToolStripMenuItem_Click;
            // 
            // rentalDepositsToolStripMenuItem
            // 
            rentalDepositsToolStripMenuItem.Image = Properties.Resources.deposit;
            rentalDepositsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            rentalDepositsToolStripMenuItem.Name = "rentalDepositsToolStripMenuItem";
            rentalDepositsToolStripMenuItem.Size = new Size(246, 38);
            rentalDepositsToolStripMenuItem.Text = "تأمينات الإيجارات";
            rentalDepositsToolStripMenuItem.Click += rentalDepositsToolStripMenuItem_Click;
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(243, 6);
            // 
            // reportsCenterToolStripMenuItem
            // 
            reportsCenterToolStripMenuItem.Image = Properties.Resources.reportCenter;
            reportsCenterToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            reportsCenterToolStripMenuItem.Name = "reportsCenterToolStripMenuItem";
            reportsCenterToolStripMenuItem.Size = new Size(246, 38);
            reportsCenterToolStripMenuItem.Text = "مركز التقارير";
            reportsCenterToolStripMenuItem.Click += reportsCenterToolStripMenuItem_Click;
            // 
            // buildingProfitabilityReportToolStripMenuItem
            // 
            buildingProfitabilityReportToolStripMenuItem.Image = Properties.Resources.profit;
            buildingProfitabilityReportToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            buildingProfitabilityReportToolStripMenuItem.Name = "buildingProfitabilityReportToolStripMenuItem";
            buildingProfitabilityReportToolStripMenuItem.Size = new Size(246, 38);
            buildingProfitabilityReportToolStripMenuItem.Text = "تقرير ربحية المباني";
            buildingProfitabilityReportToolStripMenuItem.Click += buildingProfitabilityReportToolStripMenuItem_Click;
            // 
            // realEstateManagementToolStripMenuItem
            // 
            realEstateManagementToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { buildingsToolStripMenuItem, apartmentManagementToolStripMenuItem });
            realEstateManagementToolStripMenuItem.Image = Properties.Resources.real_estate;
            realEstateManagementToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            realEstateManagementToolStripMenuItem.Name = "realEstateManagementToolStripMenuItem";
            realEstateManagementToolStripMenuItem.Size = new Size(194, 68);
            realEstateManagementToolStripMenuItem.Text = "إدارة العقارات";
            // 
            // buildingsToolStripMenuItem
            // 
            buildingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addBuildingToolStripMenuItem });
            buildingsToolStripMenuItem.Image = Properties.Resources.building32;
            buildingsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            buildingsToolStripMenuItem.Name = "buildingsToolStripMenuItem";
            buildingsToolStripMenuItem.Size = new Size(155, 38);
            buildingsToolStripMenuItem.Text = "المباني";
            buildingsToolStripMenuItem.Click += buildingsToolStripMenuItem_Click;
            // 
            // addBuildingToolStripMenuItem
            // 
            addBuildingToolStripMenuItem.Name = "addBuildingToolStripMenuItem";
            addBuildingToolStripMenuItem.Size = new Size(177, 30);
            addBuildingToolStripMenuItem.Text = "إضافة مبنى";
            addBuildingToolStripMenuItem.Click += addBuildingToolStripMenuItem_Click;
            // 
            // apartmentManagementToolStripMenuItem
            // 
            apartmentManagementToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addApartmentToolStripMenuItemToolStripMenuItem });
            apartmentManagementToolStripMenuItem.Image = Properties.Resources.apartment;
            apartmentManagementToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            apartmentManagementToolStripMenuItem.Name = "apartmentManagementToolStripMenuItem";
            apartmentManagementToolStripMenuItem.Size = new Size(155, 38);
            apartmentManagementToolStripMenuItem.Text = "الشقق";
            apartmentManagementToolStripMenuItem.Click += apartmentManagementToolStripMenuItem_Click;
            // 
            // addApartmentToolStripMenuItemToolStripMenuItem
            // 
            addApartmentToolStripMenuItemToolStripMenuItem.Name = "addApartmentToolStripMenuItemToolStripMenuItem";
            addApartmentToolStripMenuItemToolStripMenuItem.Size = new Size(174, 30);
            addApartmentToolStripMenuItemToolStripMenuItem.Text = "إضافة شقة";
            addApartmentToolStripMenuItemToolStripMenuItem.Click += addApartmentToolStripMenuItemToolStripMenuItem_Click;
            // 
            // salesManagementToolStripMenuItem
            // 
            salesManagementToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saleContractsToolStripMenuItem, rentalContractsToolStripMenuItem, toolStripMenuItem5, receiptsToolStripMenuItem });
            salesManagementToolStripMenuItem.Image = Properties.Resources.sales;
            salesManagementToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            salesManagementToolStripMenuItem.Name = "salesManagementToolStripMenuItem";
            salesManagementToolStripMenuItem.Size = new Size(196, 68);
            salesManagementToolStripMenuItem.Text = "إدارة المبيعات";
            // 
            // saleContractsToolStripMenuItem
            // 
            saleContractsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { allSaleContractsToolStripMenuItem, installmentsContractsToolStripMenuItem, toolStripMenuItem7, addSaleContractToolStripMenuItem });
            saleContractsToolStripMenuItem.Image = Properties.Resources.contract;
            saleContractsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            saleContractsToolStripMenuItem.Name = "saleContractsToolStripMenuItem";
            saleContractsToolStripMenuItem.Size = new Size(220, 38);
            saleContractsToolStripMenuItem.Text = "عقود البيع";
            // 
            // allSaleContractsToolStripMenuItem
            // 
            allSaleContractsToolStripMenuItem.Name = "allSaleContractsToolStripMenuItem";
            allSaleContractsToolStripMenuItem.Size = new Size(292, 30);
            allSaleContractsToolStripMenuItem.Text = "إدارة جميع عقود البيع";
            allSaleContractsToolStripMenuItem.Click += allSaleContractsToolStripMenuItem_Click;
            // 
            // installmentsContractsToolStripMenuItem
            // 
            installmentsContractsToolStripMenuItem.Name = "installmentsContractsToolStripMenuItem";
            installmentsContractsToolStripMenuItem.Size = new Size(292, 30);
            installmentsContractsToolStripMenuItem.Text = "إدارة أقساط البيع بالتقسيط";
            installmentsContractsToolStripMenuItem.Click += installmentsContractsToolStripMenuItem_Click;
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(289, 6);
            // 
            // addSaleContractToolStripMenuItem
            // 
            addSaleContractToolStripMenuItem.Name = "addSaleContractToolStripMenuItem";
            addSaleContractToolStripMenuItem.Size = new Size(292, 30);
            addSaleContractToolStripMenuItem.Text = "إضافة عقد بيع";
            addSaleContractToolStripMenuItem.Click += addSaleContractToolStripMenuItem_Click;
            // 
            // rentalContractsToolStripMenuItem
            // 
            rentalContractsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { إدارةعقودالأيجارToolStripMenuItem, rentalInstallmentsToolStripMenuItem, toolStripMenuItem3, addRentalContractToolStripMenuItem });
            rentalContractsToolStripMenuItem.Image = Properties.Resources.installments;
            rentalContractsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            rentalContractsToolStripMenuItem.Name = "rentalContractsToolStripMenuItem";
            rentalContractsToolStripMenuItem.Size = new Size(220, 38);
            rentalContractsToolStripMenuItem.Text = "عقود الإيجار";
            // 
            // إدارةعقودالأيجارToolStripMenuItem
            // 
            إدارةعقودالأيجارToolStripMenuItem.Name = "إدارةعقودالأيجارToolStripMenuItem";
            إدارةعقودالأيجارToolStripMenuItem.Size = new Size(228, 30);
            إدارةعقودالأيجارToolStripMenuItem.Text = "إدارة عقود الأيجار";
            إدارةعقودالأيجارToolStripMenuItem.Click += rentalContractToolStripMenuItem_Click;
            // 
            // rentalInstallmentsToolStripMenuItem
            // 
            rentalInstallmentsToolStripMenuItem.Name = "rentalInstallmentsToolStripMenuItem";
            rentalInstallmentsToolStripMenuItem.Size = new Size(228, 30);
            rentalInstallmentsToolStripMenuItem.Text = "إدارة أقساط الإيجار";
            rentalInstallmentsToolStripMenuItem.Click += rentalInstallmentsToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(225, 6);
            // 
            // addRentalContractToolStripMenuItem
            // 
            addRentalContractToolStripMenuItem.Name = "addRentalContractToolStripMenuItem";
            addRentalContractToolStripMenuItem.Size = new Size(228, 30);
            addRentalContractToolStripMenuItem.Text = "إضافة عقد أيجار";
            addRentalContractToolStripMenuItem.Click += addRentalContractToolStripMenuItem_Click;
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(217, 6);
            // 
            // receiptsToolStripMenuItem
            // 
            receiptsToolStripMenuItem.Image = Properties.Resources.reciept;
            receiptsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            receiptsToolStripMenuItem.Name = "receiptsToolStripMenuItem";
            receiptsToolStripMenuItem.Size = new Size(220, 38);
            receiptsToolStripMenuItem.Text = "إيصالات القبض";
            receiptsToolStripMenuItem.Click += receiptsToolStripMenuItem_Click;
            // 
            // materialIssuesToolStripMenuItem
            // 
            materialIssuesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { purchaseInvoicesAndItemsToolStripMenuItem, supplierPaymentsToolStripMenuItem, toolStripMenuItem4, itemsToolStripMenuItem, inventoryStockToolStripMenuItem, materialIssueToolStripMenuItem });
            materialIssuesToolStripMenuItem.Image = Properties.Resources.inventory;
            materialIssuesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            materialIssuesToolStripMenuItem.Name = "materialIssuesToolStripMenuItem";
            materialIssuesToolStripMenuItem.Size = new Size(247, 68);
            materialIssuesToolStripMenuItem.Text = "المشتريات والمخزون";
            // 
            // purchaseInvoicesAndItemsToolStripMenuItem
            // 
            purchaseInvoicesAndItemsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { purchaseInvoicesToolStripMenuItem, purchaseItemsToolStripMenuItem, toolStripMenuItem8, addInvoiceToolStripMenuItem1 });
            purchaseInvoicesAndItemsToolStripMenuItem.Image = Properties.Resources.purchase32;
            purchaseInvoicesAndItemsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            purchaseInvoicesAndItemsToolStripMenuItem.Name = "purchaseInvoicesAndItemsToolStripMenuItem";
            purchaseInvoicesAndItemsToolStripMenuItem.Size = new Size(253, 38);
            purchaseInvoicesAndItemsToolStripMenuItem.Text = "المشتريات";
            // 
            // purchaseInvoicesToolStripMenuItem
            // 
            purchaseInvoicesToolStripMenuItem.Image = Properties.Resources.invoice;
            purchaseInvoicesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            purchaseInvoicesToolStripMenuItem.Name = "purchaseInvoicesToolStripMenuItem";
            purchaseInvoicesToolStripMenuItem.Size = new Size(201, 38);
            purchaseInvoicesToolStripMenuItem.Text = "الفواتير";
            purchaseInvoicesToolStripMenuItem.Click += purchaseInvoicesToolStripMenuItem_Click_1;
            // 
            // purchaseItemsToolStripMenuItem
            // 
            purchaseItemsToolStripMenuItem.Image = Properties.Resources.items;
            purchaseItemsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            purchaseItemsToolStripMenuItem.Name = "purchaseItemsToolStripMenuItem";
            purchaseItemsToolStripMenuItem.Size = new Size(201, 38);
            purchaseItemsToolStripMenuItem.Text = "الأصناف";
            purchaseItemsToolStripMenuItem.Click += purchaseItemsToolStripMenuItem_Click;
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(198, 6);
            // 
            // addInvoiceToolStripMenuItem1
            // 
            addInvoiceToolStripMenuItem1.ImageScaling = ToolStripItemImageScaling.None;
            addInvoiceToolStripMenuItem1.Name = "addInvoiceToolStripMenuItem1";
            addInvoiceToolStripMenuItem1.Size = new Size(201, 38);
            addInvoiceToolStripMenuItem1.Text = "إضافة فاتورة";
            addInvoiceToolStripMenuItem1.Click += addInvoiceToolStripMenuItem1_Click;
            // 
            // supplierPaymentsToolStripMenuItem
            // 
            supplierPaymentsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addPaymentToolStripMenuItem });
            supplierPaymentsToolStripMenuItem.Image = Properties.Resources.payment;
            supplierPaymentsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            supplierPaymentsToolStripMenuItem.Name = "supplierPaymentsToolStripMenuItem";
            supplierPaymentsToolStripMenuItem.Size = new Size(253, 38);
            supplierPaymentsToolStripMenuItem.Text = "المدفوعات";
            supplierPaymentsToolStripMenuItem.Click += supplierPaymentsToolStripMenuItem_Click;
            // 
            // addPaymentToolStripMenuItem
            // 
            addPaymentToolStripMenuItem.Name = "addPaymentToolStripMenuItem";
            addPaymentToolStripMenuItem.Size = new Size(180, 30);
            addPaymentToolStripMenuItem.Text = "إضافة دفعة";
            addPaymentToolStripMenuItem.Click += addPaymentToolStripMenuItem_Click;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(250, 6);
            // 
            // itemsToolStripMenuItem
            // 
            itemsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addItemToolStripMenuItem });
            itemsToolStripMenuItem.Image = Properties.Resources.items;
            itemsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            itemsToolStripMenuItem.Name = "itemsToolStripMenuItem";
            itemsToolStripMenuItem.Size = new Size(253, 38);
            itemsToolStripMenuItem.Text = "الأصناف";
            itemsToolStripMenuItem.Click += itemsToolStripMenuItem_Click;
            // 
            // addItemToolStripMenuItem
            // 
            addItemToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addItemToolStripMenuItem.Name = "addItemToolStripMenuItem";
            addItemToolStripMenuItem.Size = new Size(182, 30);
            addItemToolStripMenuItem.Text = "إضافة صنف";
            addItemToolStripMenuItem.Click += addItemToolStripMenuItem_Click;
            // 
            // inventoryStockToolStripMenuItem
            // 
            inventoryStockToolStripMenuItem.Image = Properties.Resources.stock;
            inventoryStockToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            inventoryStockToolStripMenuItem.Name = "inventoryStockToolStripMenuItem";
            inventoryStockToolStripMenuItem.Size = new Size(253, 38);
            inventoryStockToolStripMenuItem.Text = "مخزون المستودعات";
            inventoryStockToolStripMenuItem.Click += inventoryStockToolStripMenuItem_Click;
            // 
            // materialIssueToolStripMenuItem
            // 
            materialIssueToolStripMenuItem.Image = Properties.Resources.material;
            materialIssueToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            materialIssueToolStripMenuItem.Name = "materialIssueToolStripMenuItem";
            materialIssueToolStripMenuItem.Size = new Size(253, 38);
            materialIssueToolStripMenuItem.Text = "صرف المواد";
            materialIssueToolStripMenuItem.Click += materialIssueToolStripMenuItem_Click;
            // 
            // peopleManagementToolStripMenuItem
            // 
            peopleManagementToolStripMenuItem.Image = Properties.Resources.people64;
            peopleManagementToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            peopleManagementToolStripMenuItem.Name = "peopleManagementToolStripMenuItem";
            peopleManagementToolStripMenuItem.Size = new Size(202, 68);
            peopleManagementToolStripMenuItem.Text = "إدارة الأشخاص";
            peopleManagementToolStripMenuItem.Click += peopleManagementToolStripMenuItem_Click;
            // 
            // systemManagementToolStripMenuItem
            // 
            systemManagementToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { usersToolStripMenuItem1, toolStripMenuItem1, companyInformationToolStripMenuItem2, settingsToolStripMenuItem1, toolStripMenuItem2, changePasswordoolStripMenuItem, تسجيلخروجToolStripMenuItem, exitAppoolStripMenuItem });
            systemManagementToolStripMenuItem.Image = Properties.Resources.user64;
            systemManagementToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            systemManagementToolStripMenuItem.Name = "systemManagementToolStripMenuItem";
            systemManagementToolStripMenuItem.Size = new Size(178, 68);
            systemManagementToolStripMenuItem.Text = "إدارة النظام";
            // 
            // usersToolStripMenuItem1
            // 
            usersToolStripMenuItem1.Image = Properties.Resources.users;
            usersToolStripMenuItem1.ImageScaling = ToolStripItemImageScaling.None;
            usersToolStripMenuItem1.Name = "usersToolStripMenuItem1";
            usersToolStripMenuItem1.Size = new Size(217, 38);
            usersToolStripMenuItem1.Text = "المستخدمون";
            usersToolStripMenuItem1.Click += usersToolStripMenuItem1_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(214, 6);
            // 
            // companyInformationToolStripMenuItem2
            // 
            companyInformationToolStripMenuItem2.Image = Properties.Resources.company;
            companyInformationToolStripMenuItem2.ImageScaling = ToolStripItemImageScaling.None;
            companyInformationToolStripMenuItem2.Name = "companyInformationToolStripMenuItem2";
            companyInformationToolStripMenuItem2.Size = new Size(217, 38);
            companyInformationToolStripMenuItem2.Text = "\tبيانات الشركة";
            // 
            // settingsToolStripMenuItem1
            // 
            settingsToolStripMenuItem1.Image = Properties.Resources.settings32;
            settingsToolStripMenuItem1.ImageScaling = ToolStripItemImageScaling.None;
            settingsToolStripMenuItem1.Name = "settingsToolStripMenuItem1";
            settingsToolStripMenuItem1.Size = new Size(217, 38);
            settingsToolStripMenuItem1.Text = "إعدادات النظام";
            settingsToolStripMenuItem1.Click += settingsToolStripMenuItem1_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(214, 6);
            // 
            // changePasswordoolStripMenuItem
            // 
            changePasswordoolStripMenuItem.Image = Properties.Resources.change_password32;
            changePasswordoolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            changePasswordoolStripMenuItem.Name = "changePasswordoolStripMenuItem";
            changePasswordoolStripMenuItem.Size = new Size(217, 38);
            changePasswordoolStripMenuItem.Text = "تغيير كلمة السر";
            changePasswordoolStripMenuItem.Click += changePasswordoolStripMenuItem_Click;
            // 
            // تسجيلخروجToolStripMenuItem
            // 
            تسجيلخروجToolStripMenuItem.Image = Properties.Resources.logout;
            تسجيلخروجToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            تسجيلخروجToolStripMenuItem.Name = "تسجيلخروجToolStripMenuItem";
            تسجيلخروجToolStripMenuItem.Size = new Size(217, 38);
            تسجيلخروجToolStripMenuItem.Text = "تسجيل خروج";
            تسجيلخروجToolStripMenuItem.Click += LogoutToolStripMenuItem_Click;
            // 
            // exitAppoolStripMenuItem
            // 
            exitAppoolStripMenuItem.Image = Properties.Resources.Close_32;
            exitAppoolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            exitAppoolStripMenuItem.Name = "exitAppoolStripMenuItem";
            exitAppoolStripMenuItem.Size = new Size(217, 38);
            exitAppoolStripMenuItem.Text = "إغلاق البرنامج";
            exitAppoolStripMenuItem.Click += exitAppoolStripMenuItem_Click;
            // 
            // pbLogo
            // 
            pbLogo.Dock = DockStyle.Fill;
            pbLogo.Image = Properties.Resources.background;
            pbLogo.Location = new Point(0, 72);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(1382, 561);
            pbLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogo.TabIndex = 27;
            pbLogo.TabStop = false;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1382, 633);
            Controls.Add(pbLogo);
            Controls.Add(msNav);
            IsMdiContainer = true;
            Name = "frmMain";
            Text = "frmDashboard";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            msNav.ResumeLayout(false);
            msNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip msNav;
        private ToolStripMenuItem realEstateManagementToolStripMenuItem;
        private ToolStripMenuItem apartmentManagementToolStripMenuItem;
        private ToolStripMenuItem manageTestTypesToolStripMenuItem;
        private ToolStripMenuItem manageUsersPermissionsToolStripMenuItem;
        private ToolStripMenuItem peopleToolStripMenuItem;
        private ToolStripMenuItem dashboardToolStripMenuItem;
        private ToolStripMenuItem salesManagementToolStripMenuItem;
        private ToolStripMenuItem accountSettingsToolStripMenuItem;
        private ToolStripMenuItem currentUserInfoToolStripMenuItem;
        private ToolStripMenuItem changePasswordToolStripMenuItem;
        private ToolStripMenuItem materialIssuesToolStripMenuItem;
        private ToolStripMenuItem buildingProfitabilityToolStripMenuItem;
        private ToolStripMenuItem systemManagementToolStripMenuItem;
        private ToolStripMenuItem salesToolStripMenuItem;
        private ToolStripMenuItem purchasesToolStripMenuItem;
        private ToolStripMenuItem الشققToolStripMenuItem;
        private ToolStripMenuItem التشطيباتToolStripMenuItem;
        private ToolStripMenuItem saleContractsToolStripMenuItem;
        private ToolStripMenuItem rentalContractsToolStripMenuItem;
        private ToolStripMenuItem buildingsToolStripMenuItem;
        private ToolStripMenuItem receiptsToolStripMenuItem;
        private ToolStripMenuItem الوحداتToolStripMenuItem;
        private ToolStripMenuItem الأرصدةToolStripMenuItem;
        private ToolStripMenuItem الصرفوالحركاتToolStripMenuItem;
        private ToolStripMenuItem purchaseInvoicesAndItemsToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem usersToolStripMenuItem1;
        private ToolStripMenuItem companyInformationToolStripMenuItem2;
        private ToolStripMenuItem settingsToolStripMenuItem1;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem تسجيلخروجToolStripMenuItem;
        private PictureBox pbLogo;
        private ToolStripMenuItem supplierPaymentsToolStripMenuItem;
        private ToolStripMenuItem itemsToolStripMenuItem;
        private ToolStripMenuItem inventoryStockToolStripMenuItem;
        private ToolStripMenuItem materialIssueToolStripMenuItem;
        private ToolStripMenuItem expensesToolStripMenuItem; 
        private ToolStripMenuItem changePasswordoolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem5;
        private ToolStripSeparator toolStripMenuItem4;
        private ToolStripMenuItem exitAppoolStripMenuItem;
        private ToolStripMenuItem المصروفاتToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem6; 
        private ToolStripMenuItem buildingProfitabilityReportToolStripMenuItem;
        private ToolStripMenuItem reportsCenterToolStripMenuItem;
        private ToolStripMenuItem peopleManagementToolStripMenuItem;
        private ToolStripMenuItem allSaleContractsToolStripMenuItem;
        private ToolStripMenuItem installmentsContractsToolStripMenuItem;
        private ToolStripMenuItem addExpenseToolStripMenuItem;
        private ToolStripMenuItem addBuildingToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem7;
        private ToolStripMenuItem addSaleContractToolStripMenuItem;
        private ToolStripMenuItem addApartmentToolStripMenuItemToolStripMenuItem;
        private ToolStripMenuItem إدارةعقودالأيجارToolStripMenuItem;
        private ToolStripMenuItem rentalInstallmentsToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem3;
        private ToolStripMenuItem addRentalContractToolStripMenuItem;
        private ToolStripMenuItem rentalDepositsToolStripMenuItem;
        private ToolStripMenuItem purchaseInvoicesToolStripMenuItem;
        private ToolStripMenuItem purchaseItemsToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem8;
        private ToolStripMenuItem addInvoiceToolStripMenuItem1;
        private ToolStripMenuItem إدارةالمدفوعاتToolStripMenuItem;
        private ToolStripMenuItem addPaymentToolStripMenuItem;
        private ToolStripMenuItem addItemToolStripMenuItem;
    }
}