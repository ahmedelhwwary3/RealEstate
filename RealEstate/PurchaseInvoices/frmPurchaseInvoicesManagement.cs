using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Expenses.Enums;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;
using DataAccessLayer.Repositories.Users.Enums;
using DataAccessLayer.Repositories.SupplierPayments.Enums;
using RealEstate.Expenses;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.SupplierPayments;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstate.PurchaseInvoices
{
    public partial class frmPurchaseInvoicesManagement : frmBase
    {
        private SearchPurchaseInvoicesRequest _searchRequest = new SearchPurchaseInvoicesRequest();
        public frmPurchaseInvoicesManagement()
        {
            InitializeComponent();
        }

        private void frmPurchaseInvoicesManagement_Load(object sender, EventArgs e)
        {
            cbPaymentStatus.FillComboBox<enSupplierPaymentStatus>(Messages.AllPaymentStatuses);
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInvoices();
        }

        private GetPeriodResponse GetPeriod()
        {
            var period = _purchaseInvoiceService.GetPeriod(new GetPurchaseInvoicesPeriodRequest
            {
                PaymentStatus = cbPaymentStatus.MapEnumValue<enSupplierPaymentStatus>(),
                SearchText = txtFilterValue.Text.Trim()
            });
            return period;
        }

        private void SearchInvoices()
        {
            var invoices = _purchaseService.SearchPurchaseInvoices(_searchRequest);
            dgvPurchaseInvoices.DataSource = invoices;
            lblCount.Text = dgvPurchaseInvoices.Rows.Count.ToString("N0");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchInvoices();
        }

        private void btnAddInvoice_Click(object sender, EventArgs e)
        {
            frmAddPurchaseInvoice frm = new frmAddPurchaseInvoice();
            frm.ShowDialog();
            frmPurchaseInvoicesManagement_Load(null, null);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvPurchaseInvoices);
        }

        private void dgvExports_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

            if (dgvPurchaseInvoices.Columns.Count != 10)
                throw new Exception();

            // Hidden Columns
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.PurchaseInvoiceId)].Visible = false;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.PersonId)].Visible = false;

            // Header Text
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.SupplierInvoiceNumber)].HeaderText = Messages.SupplierInvoiceNumber;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.InvoiceDate)].HeaderText = Messages.InvoiceDate;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.ItemsCount)].HeaderText = Messages.ItemsCount;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.DiscountAmount)].HeaderText = Messages.DiscountAmount;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.AdditionalCosts)].HeaderText = Messages.AdditionalCosts;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.TotalPaid)].HeaderText = Messages.TotalPaid;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.DueAmount)].HeaderText = Messages.DueAmount;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.RemainingAmount)].HeaderText = Messages.RemainingAmount;

            // Display Order
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.SupplierInvoiceNumber)].DisplayIndex = 0;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.InvoiceDate)].DisplayIndex = 1;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.ItemsCount)].DisplayIndex = 2;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.DiscountAmount)].DisplayIndex = 3;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.AdditionalCosts)].DisplayIndex = 4;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.DueAmount)].DisplayIndex = 5;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.TotalPaid)].DisplayIndex = 6;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.RemainingAmount)].DisplayIndex = 7;

            // Column Widths
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.SupplierInvoiceNumber)].Width = 150;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.InvoiceDate)].Width = 110;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.ItemsCount)].Width = 90;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.DiscountAmount)].Width = 120;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.AdditionalCosts)].Width = 120;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.TotalPaid)].Width = 120;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.DueAmount)].Width = 120;
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.RemainingAmount)].Width = 130;

            // Date Format
            dgvPurchaseInvoices.Columns[nameof(PurchaseInvoicesItemResponse.InvoiceDate)]
                .DefaultCellStyle.Format = GlobalFormats.DataGridViewDate;

            // Numeric Formats
            dgvPurchaseInvoices.SetCountFormat(
                nameof(PurchaseInvoicesItemResponse.ItemsCount),
                nameof(PurchaseInvoicesItemResponse.AdditionalCosts),
                nameof(PurchaseInvoicesItemResponse.DiscountAmount),
                nameof(PurchaseInvoicesItemResponse.TotalPaid),
                nameof(PurchaseInvoicesItemResponse.DueAmount),
                nameof(PurchaseInvoicesItemResponse.RemainingAmount)
            );

        }

        private void dgvExports_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvPurchaseInvoices.SetEnumFormatting(e);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInvoices();
        }

        private void dtpMin_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            SearchInvoices();
        }

        private void dtpMax_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            SearchInvoices();
        }

        private void cbPaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.PaymentStatus = cbPaymentStatus.MapEnumValue<enSupplierPaymentStatus>();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInvoices();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvPurchaseInvoices.CurrentRow == null || dgvPurchaseInvoices.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            decimal remainingAmount = (decimal)dgvPurchaseInvoices.CurrentRow.Cells[nameof(PurchaseInvoicesItemResponse.RemainingAmount)].Value;
            deleteToolStripMenuItem.Enabled = Session.User.UserType == enUserType.Admin;
            addPaymentToolStripMenuItem.Enabled = remainingAmount > 0;
        }

        private void addPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long invoiceId = (long)dgvPurchaseInvoices.CurrentRow.Cells[nameof(PurchaseInvoicesItemResponse.PurchaseInvoiceId)].Value;
            long personId = (long)dgvPurchaseInvoices.CurrentRow.Cells[nameof(PurchaseInvoicesItemResponse.PersonId)].Value;
            frmAddSupplierPayment frm = new frmAddSupplierPayment(invoiceId,frmAddSupplierPayment.enMode.Invoice);
            frm.ShowDialog();
            frmPurchaseInvoicesManagement_Load(sender, e);
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddInvoice.PerformClick();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long invoiceId = (long)dgvPurchaseInvoices.CurrentRow.Cells[nameof(PurchaseInvoicesItemResponse.PurchaseInvoiceId)].Value;
            frmPurchaseInvoiceDetails frm = new frmPurchaseInvoiceDetails(invoiceId);
            frm.ShowDialog();
            frmPurchaseInvoicesManagement_Load(sender, e);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvPurchaseInvoices.CurrentRow.Cells;
            long purchaseInvoiceId = (long)cells[nameof(SupplierPaymentAllocationItemResponse.PurchaseInvoiceId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeleteInvoiceWithPaymentsText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _purchaseInvoiceService.DeleteWithPaymentsAndItems(purchaseInvoiceId,Session.User.UserId);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.Message,
                Messages.FailCaption,
              MessageBoxButtons.OK,
              MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(response.Message,
                    Messages.SuccessCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            SearchInvoices();
        }
    }
}
