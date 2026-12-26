using DataAccessLayer.Repositories.Users.Enums;
using PresentationLayer.Core;
using PresentationLayer.Users;
using RealEstate.Buildings;
using RealEstate.Contracts;
using RealEstate.Contracts.RentalContracts;
using RealEstate.Dashboards;
using RealEstate.Expenses;
using RealEstate.Global.Helpers;
using RealEstate.Inventory;
using RealEstate.People;
using RealEstate.PurchaseInvoices;
using RealEstate.Reciepts;
using RealEstate.SupplierPayments;
using RealEstate.Users;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstate.Core
{
    public partial class frmMain : Form
    {
        private AutoLockManager _autoLockManager;
        private readonly frmLogin _frmLogin;
        public frmMain(frmLogin frmLogin)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            SetAutoLockTimer();
            HandleFormsAccessibility();
        }

        private void HandleFormsAccessibility()
        {
            if (Session.User.UserType == enUserType.Employee)
            {
                usersToolStripMenuItem1.Enabled = false;
                settingsToolStripMenuItem1.Enabled = false;
            }
        }

        private void SetAutoLockTimer()
        {
            if (Session.User.AutoLockSetting.HasValue)
            {
                _autoLockManager = new AutoLockManager(
                 autoLockTime: Session.User.AutoLockSetting.Value,
                  () => LogoutToolStripMenuItem_Click(null, null));
                _autoLockManager.Start();
            }
        }

        private void LogoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _frmLogin.Show();
            this.Close();
        }

        private void usersToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmUsersManagement frm = new frmUsersManagement();
            frm.ShowDialogIfAdmin();
        }

        private void settingsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddEditSettings frm = new frmAddEditSettings();
            frm.ShowDialogIfAdmin();
        }

        private void changePasswordoolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            frm.ShowDialog();
        }

        private void exitAppoolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowExitMessage();
        }

        private void ShowExitMessage()
        {
            if (MessageBox.Show(
                 Messages.ConfirmExitAppText,
                 Messages.ConfirmExitAppCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            Application.Exit();
        }

        private void salesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSalesDashboard frm = new frmSalesDashboard();
            frm.ShowDialog();
        }

        private void receiptsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRecieptsManagement frm = new frmRecieptsManagement();
            frm.ShowDialog();
        }

        private void supplierPaymentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSupplierPaymentManagement frm = new frmSupplierPaymentManagement();
            frm.ShowDialog();
        }

        private void itemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInventoryItemsManagement frm = new frmInventoryItemsManagement();
            frm.ShowDialog();
        }

        private void materialIssueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMaterialIssuesManagement frm = new frmMaterialIssuesManagement();
            frm.ShowDialog();
        }

        private void purchasesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPurchasesDashboard frm = new frmPurchasesDashboard();
            frm.ShowDialog();
        }

        private void reportsCenterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReportsCenter frm = new frmReportsCenter();
            frm.ShowDialog();
        }

        private void expensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmExpensesManagement frm = new frmExpensesManagement();
            frm.ShowDialog();
        }

        private void buildingProfitabilityReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBuildingProfitability frm = new frmBuildingProfitability();
            frm.ShowDialog();
        }

        private void buildingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBuildingsManagement frm = new frmBuildingsManagement();
            frm.ShowDialog();
        }

        private void apartmentManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmApartmentsManagement frm = new frmApartmentsManagement();
            frm.ShowDialog();
        }

        private void peopleManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPeopleManagement frm = new frmPeopleManagement();
            frm.ShowDialog();
        }

        private void allSaleContractsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSalesContrantsManagement frm = new frmSalesContrantsManagement();
            frm.ShowDialog();
        }

        private void installmentsContractsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSaleInstallmentsManagement frm = new frmSaleInstallmentsManagement();
            frm.ShowDialog();
        }

        private void addExpenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditExpense frm = new frmAddEditExpense();
            frm.ShowDialog();
        }

        private void addBuildingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditBuilding frm = new frmAddEditBuilding();
            frm.ShowDialog();
        }

        private void addSaleContractToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditSaleContract frm = new frmAddEditSaleContract();
            frm.ShowDialog();
        }

        private void addApartmentToolStripMenuItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditApartment frm = new frmAddEditApartment();
            frm.ShowDialog();
        }

        private void rentalContractToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRentalContractsManagement frm = new frmRentalContractsManagement();
            frm.ShowDialog();
        }

        private void rentalInstallmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRentalInstallmentsManagement frm = new frmRentalInstallmentsManagement();
            frm.ShowDialog();
        }

        private void addRentalContractToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditRentalContract frm = new frmAddEditRentalContract();
            frm.ShowDialog();
        }

        private void rentalDepositsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRentalDepositsDashboard frm = new frmRentalDepositsDashboard();
            frm.ShowDialog();
        }

        private void purchaseInvoicesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmPurchaseInvoicesManagement frm = new frmPurchaseInvoicesManagement();
            frm.ShowDialog();
        }

        private void purchaseItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPurchasedItemsManagement frm = new frmPurchasedItemsManagement();
            frm.ShowDialog();
        }

        private void addInvoiceToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddPurchaseInvoice frm = new frmAddPurchaseInvoice();
            frm.ShowDialog();
        }

        private void addPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddSupplierPayment frm = new frmAddSupplierPayment();
            frm.ShowDialog();
        }

        private void addItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditItem frm = new frmAddEditItem();
            frm.ShowDialog();
        }

        private void addMaterialIssueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddMaterialIssue frm = new frmAddMaterialIssue();
            frm.ShowDialog();
        }
    }
}
