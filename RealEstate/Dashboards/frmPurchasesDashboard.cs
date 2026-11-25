using BusinessLayer.Purchase;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Contracts;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.Inventory;
using RealEstate.Items;
using RealEstate.PurchaseInvoices;
using RealEstate.SupplierPayments;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Dashboards
{
    public partial class frmPurchasesDashboard : frmBase
    {
        private readonly IPurchaseService _purchaseService;
        public frmPurchasesDashboard( )
        { 
            InitializeComponent();
            _purchaseService = Program.ServiceProvider.GetRequiredService<IPurchaseService>();
            if (_purchaseService == null)
                return;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmPurchasesDashboard_Load(null, null);
        }

        private async void frmPurchasesDashboard_Load(object sender, EventArgs e)
        {
            SetDefalutValues();
            await SearchPurchasesAsync();
        }

        private async Task SearchPurchasesAsync()
        {
            var purchases = await _purchaseService.GetPurchaseOverviewAsync();

            lblTotalPurchaseInvoicesCount.Text = purchases.PurchasingOverview.TotalPurchaseInvoicesCount.ToString("N0");
            lblTotalPurchaseInvoicesValue.Text = purchases.PurchasingOverview.TotalPurchaseInvoicesValue.ToString("N0");
            lblTotalSuppliersCount.Text = purchases.PurchasingOverview.TotalSuppliersCount.ToString("N0");

            lblTotalSupplierPaymentsValue.Text = purchases.SupplierPaymentsOverview.TotalSupplierPaymentsValue.ToString("N0");

            lblPaidInvoicesCount.Text = purchases.SupplierPaymentsOverview.PaidInvoicesCount.ToString("N0");
            lblPaidInvoicesValue.Text = purchases.SupplierPaymentsOverview.PaidInvoicesValue.ToString("N0");
            lblPaidInvoicesPercent.Text = purchases.SupplierPaymentsOverview.PaidInvoicesPercentage.ToPercentageString();

            lblPartiallyPaidInvoicesCount.Text = purchases.SupplierPaymentsOverview.PartiallyPaidInvoicesCount.ToString("N0");
            lblPartiallyPaidInvoicesValue.Text = purchases.SupplierPaymentsOverview.PartiallyPaidInvoicesValue.ToString("N0");
            lblPartiallyPaidInvoicesPercent.Text = purchases.SupplierPaymentsOverview.PartiallyPaidInvoicesPercentage.ToPercentageString();

            lblUnpaidInvoicesCount.Text = purchases.SupplierPaymentsOverview.UnpaidInvoicesCount.ToString("N0");
            lblUnpaidInvoicesValue.Text = purchases.SupplierPaymentsOverview.UnpaidInvoicesValue.ToString("N0");
            lblUnpaidInvoicesPercent.Text = purchases.SupplierPaymentsOverview.UnpaidInvoicesPercentage.ToPercentageString();

            lblTotalPurchaseInvoicesPercent.Text = purchases.SupplierPaymentsOverview.TotalInvoicesPercentage.ToPercentageString();

            lblOutstandingPurchaseBalances.Text = purchases.SupplierPaymentsOverview.OutstandingPurchaseBalances.ToString("N0");

            lblTotalItemsCount.Text = purchases.InventoryOverview.TotalItemsCount.ToString("N0");
            lblAvailableStock.Text = purchases.InventoryOverview.AvailableStock.ToString("N0");



        }
        private void SetDefalutValues()
        {
            lblTotalPurchaseInvoicesCount.Text = Messages.NotAvailable;
            lblTotalPurchaseInvoicesValue.Text = Messages.NotAvailable;
            lblTotalSuppliersCount.Text = Messages.NotAvailable; 
            lblTotalSupplierPaymentsValue.Text = Messages.NotAvailable; 
            lblPaidInvoicesCount.Text = Messages.NotAvailable;
            lblPaidInvoicesValue.Text = Messages.NotAvailable;
            lblPaidInvoicesPercent.Text = Messages.NotAvailable; 
            lblPartiallyPaidInvoicesCount.Text = Messages.NotAvailable;
            lblPartiallyPaidInvoicesValue.Text = Messages.NotAvailable;
            lblPartiallyPaidInvoicesPercent.Text = Messages.NotAvailable; 
            lblUnpaidInvoicesCount.Text = Messages.NotAvailable;
            lblUnpaidInvoicesValue.Text = Messages.NotAvailable;
            lblUnpaidInvoicesPercent.Text = Messages.NotAvailable; 
            lblTotalPurchaseInvoicesPercent.Text = Messages.NotAvailable; 
            lblOutstandingPurchaseBalances.Text = Messages.NotAvailable; 
            lblTotalItemsCount.Text = Messages.NotAvailable;
            lblAvailableStock.Text = Messages.NotAvailable; 
        }

        private void llfrmPurchaseInvoices_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPurchaseInvoices frm = new frmPurchaseInvoices();
            frm.ShowDialog();
        }

        private void llSuppliersPaymentsManagement_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmSupplierPayments frm = new frmSupplierPayments();
            frm.ShowDialog();
        }

        private void llSuppliersManagement_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmSupplierPayments frm = new frmSupplierPayments();
            frm.ShowDialog();
        }

        private void llInventoryStockManagement_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInventoryStock frm = new frmInventoryStock();
            frm.ShowDialog();
        }

        private void llItemsManagement_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmItemsManagement frm = new frmItemsManagement();
            frm.ShowDialog();
        }

        private void llMaterialIssueManagement_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmMaterialIssue frm = new frmMaterialIssue();
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
