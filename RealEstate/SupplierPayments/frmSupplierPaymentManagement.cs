using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;
using DataAccessLayer.Repositories.SupplierPayments.Enums;
using DataAccessLayer.Repositories.User.DTOs;
using DataAccessLayer.Repositories.Users.Enums;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.PurchaseInvoices;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstate.SupplierPayments
{
    public partial class frmSupplierPaymentManagement : frmBase
    {
        private SearchSupplierInvoiceRequest _search = new SearchSupplierInvoiceRequest();
        public frmSupplierPaymentManagement()
        {
            InitializeComponent();
        }

        private void btnAddNewReciept_Click(object sender, EventArgs e)
        {
            frmAddSupplierPayment frm = new frmAddSupplierPayment();
            frm.ShowDialog();
            frmSupplierPaymentManagement_Load(sender, e);
        }

        private void frmSupplierPaymentManagement_Load(object sender, EventArgs e)
        {
            cbPaymentStatus.FillComboBox<enSupplierPaymentStatus>(Messages.AllPaymentStatuses);
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchPayments();
        }

        private GetPeriodResponse GetPeriod()
        {
            var period = _supplierPaymentAllocationService.GetPeriod(txtFilterValue.Text.Trim());
            return period;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchPayments();
        }

        private void SearchPayments()
        {
            var payments = _supplierPaymentAllocationService.SearchPayments(_search);
            dgvPaymentAllocations.DataSource = payments;
            lblCount.Text = dgvPaymentAllocations.Rows.Count.ToString("N0");
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvPaymentAllocations);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _search.SearchText = txtFilterValue.Text.Trim();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchPayments();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvPayments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvPaymentAllocations.SetEnumFormatting(e);
        }

        private void dgvPayments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

            if (dgvPaymentAllocations.Columns.Count != 10)
                throw new Exception();

            dgvPaymentAllocations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PurchaseInvoiceId)].Visible = false;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.SupplierPaymentAllocationId)].Visible = false;

            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PersonId)].HeaderText = Messages.PersonId;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.SupplierPaymentId)].HeaderText = Messages.SupplierPaymentId;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.FullName)].HeaderText = Messages.FullName;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.SupplierInvoiceNumber)].HeaderText = Messages.SupplierInvoiceNumber;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PaymentDate)].HeaderText = Messages.PaymentDate;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PaidAmount)].HeaderText = Messages.PaidAmount;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.TotalDueAmount)].HeaderText = Messages.TotalInvoiceDueAmount;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.RemainingAmount)].HeaderText = Messages.RemainingAmount;

            // Column Widths
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PersonId)].Width = 70;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.SupplierPaymentId)].Width = 70;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.FullName)].Width = 120;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PaymentDate)].Width = 90;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PaidAmount)].Width = 110;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.RemainingAmount)].Width = 110;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.TotalDueAmount)].Width = 110;

            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.SupplierInvoiceNumber)].DisplayIndex = 0;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PaymentDate)].DisplayIndex = 1;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.SupplierPaymentId)].DisplayIndex = 2;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PersonId)].DisplayIndex = 3;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.FullName)].DisplayIndex = 4;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.TotalDueAmount)].DisplayIndex = 5;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PaidAmount)].DisplayIndex = 6;
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.RemainingAmount)].DisplayIndex = 7;

            dgvPaymentAllocations.SetCountFormat(
                nameof(SupplierPaymentAllocationItemResponse.PaidAmount),
                nameof(SupplierPaymentAllocationItemResponse.PersonId),
                nameof(SupplierPaymentAllocationItemResponse.TotalDueAmount),
                nameof(SupplierPaymentAllocationItemResponse.RemainingAmount));

            // Date Format
            dgvPaymentAllocations.Columns[nameof(SupplierPaymentAllocationItemResponse.PaymentDate)]
                .DefaultCellStyle.Format = GlobalFormats.DataGridViewDate;
        }

        private void dtpMin_ValueChanged(object sender, EventArgs e)
        {
            _search.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            SearchPayments();
        }

        private void dtpMax_ValueChanged(object sender, EventArgs e)
        {
            _search.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            SearchPayments();
        }

        private void cbPaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _search.PaymentStatus = cbPaymentStatus.MapEnumValue<enSupplierPaymentStatus>();
            SearchPayments();
        }

        private void addPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long purchaseInvoiceId = (long)dgvPaymentAllocations.CurrentRow.Cells[nameof(SupplierPaymentAllocationItemResponse.PurchaseInvoiceId)].Value;
            long personId = (long)dgvPaymentAllocations.CurrentRow.Cells[nameof(SupplierPaymentAllocationItemResponse.PersonId)].Value;
            frmAddSupplierPayment frm = new frmAddSupplierPayment(purchaseInvoiceId,frmAddSupplierPayment.enMode.Invoice);
            frm.ShowDialog();
            frmSupplierPaymentManagement_Load(sender, e);
        }

        private void deletePaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvPaymentAllocations.CurrentRow.Cells;
            long purchaseInvoiceId = (long)cells[nameof(SupplierPaymentAllocationItemResponse.SupplierPaymentId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeletePaymentText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _supplierPaymentService.Delete(purchaseInvoiceId);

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
            SearchPayments();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (dgvPaymentAllocations.CurrentRow == null || dgvPaymentAllocations.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            decimal remainingAmount = (decimal)dgvPaymentAllocations.CurrentRow.Cells[nameof(SupplierPaymentAllocationItemResponse.RemainingAmount)].Value;
            deletePaymentToolStripMenuItem.Enabled = Session.User.UserType == enUserType.Admin;
            addPaymentToolStripMenuItem.Enabled = remainingAmount > 0;

        }

        private void addInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddPurchaseInvoice frm = new frmAddPurchaseInvoice();
            frm.ShowDialog();
            frmSupplierPaymentManagement_Load(sender, e);
        }
    }
}
