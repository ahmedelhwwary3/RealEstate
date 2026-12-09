using DataAccessLayer.Repositories.RentalContracts.DTOs;
using RealEstate.Contracts;
using RealEstate.Contracts.RentalContracts;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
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
    public partial class frmRentalDepositsDashboard : frmBase
    {
        public frmRentalDepositsDashboard()
        {
            InitializeComponent();
        }

        private async void frmRentalDepositsDashboard_Load(object sender, EventArgs e)
        {
            var summary = await _rentalContractService.GetDepositsSummaryAsync();
            if (summary == null)
            {
                SetDefaultValues();
                return;
            }
            LoadDataAsync(summary);
        }

        private void LoadDataAsync(GetDepositsSummaryResponse summary)
        {
            lblNotRefundedContractsCount.Text = summary.ContractsNotRefundedDepositCount.ToString("N0");
            lblNotRefundedContractValue.Text = summary.TotalContractsNotRefundedDepositAmount.ToString("N0");
            lblNotRefundedContractPercent.Text = summary.TotalContractsFullyNotRefundedDepositPercentage.ToPercentageString();

            lblPartiallyRefundedContractsCount.Text = summary.ContractsPartiallyRefundedDepositCount.ToString("N0");
            lblPartiallyRefundedContractsValue.Text = summary.TotalContractsPartiallyRefundedDepositAmount.ToString("N0");
            lblPartiallyRefundedContractsPercent.Text = summary.TotalContractsPartiallyRefundedDepositPercentage.ToPercentageString();

            lblReturnedContractsCount.Text = summary.RefundedDepositContractsCount.ToString("N0");
            lblReturnedContractsValue.Text = summary.TotalContractsRefundedDepositsAmount.ToString("N0");
            lblReturnedContractsPercent.Text = summary.ContractsRefundedDepositsAmountPercentage.ToPercentageString();

            lblTotalContractsCount.Text = summary.RentalContractsCount.ToString("N0");
            lblTotalContractsCountValue.Text = summary.TotalRentalContractsDepositsAmount.ToString("N0");
            lblTotalContractsPercent.Text = 100.ToPercentageString();
        }

        private void SetDefaultValues()
        {
            lblNotRefundedContractsCount.Text = Messages.NotAvailable;
            lblNotRefundedContractValue.Text = Messages.NotAvailable;
            lblNotRefundedContractPercent.Text = Messages.NotAvailable;

            lblPartiallyRefundedContractsCount.Text = Messages.NotAvailable;
            lblPartiallyRefundedContractsValue.Text = Messages.NotAvailable;
            lblPartiallyRefundedContractsPercent.Text = Messages.NotAvailable;
            lblNotRefundedContractsCount.Text = Messages.NotAvailable;

            lblReturnedContractsCount.Text = Messages.NotAvailable;
            lblReturnedContractsValue.Text = Messages.NotAvailable;
            lblReturnedContractsPercent.Text = Messages.NotAvailable;

            lblTotalContractsCount.Text = Messages.NotAvailable;
            lblTotalContractsCountValue.Text = Messages.NotAvailable;
            lblTotalContractsPercent.Text = Messages.NotAvailable;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmRentalDepositsDashboard_Load(sender, e);
        }

        private void llPurchasesManagement_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRentalContractsManagement frm = new frmRentalContractsManagement();
            frm.ShowDialog();
        }

        private void llSuppliersPaymentsManagement_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRentalInstallmentsManagement frm = new frmRentalInstallmentsManagement();
            frm.ShowDialog();
        }
    }
}
