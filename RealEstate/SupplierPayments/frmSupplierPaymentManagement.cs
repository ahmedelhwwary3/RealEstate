using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;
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
            dgvPayments.DataSource = payments;
            lblCount.Text = dgvPayments.Rows.Count.ToString("N0");
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvPayments);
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
            dgvPayments.SetEnumFormatting(e);
        }

        private void dgvPayments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

            if (dgvPayments.Columns.Count != 9)
                throw new Exception();

            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.PurchaseInvoiceId)].Visible = false;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.SupplierPaymentAllocationId)].Visible = false;

            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.PersonId)].HeaderText = Messages.PersonId;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.FullName)].HeaderText = Messages.FullName;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.SupplierInvoiceNumber)].HeaderText = Messages.SupplierInvoiceNumber;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.PaymentDate)].HeaderText = Messages.PaymentDate;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.Amount)].HeaderText = Messages.Amount;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.TotalDueAmount)].HeaderText = Messages.TotalInvoiceDueAmount;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.RemainingAmount)].HeaderText = Messages.RemainingAmount;

            // Column Widths
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.PersonId)].Width = 70;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.FullName)].Width = 120;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.PaymentDate)].Width = 90;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.Amount)].Width = 110;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.RemainingAmount)].Width = 110;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.TotalDueAmount)].Width = 110;

            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.SupplierInvoiceNumber)].DisplayIndex = 0;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.PaymentDate)].DisplayIndex = 1;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.PersonId)].DisplayIndex = 2;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.FullName)].DisplayIndex = 3;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.TotalDueAmount)].DisplayIndex = 4;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.Amount)].DisplayIndex = 5;
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.RemainingAmount)].DisplayIndex = 6;

            //dgvReciepts.Columns[nameof(RecieptItemResponse.ReceiptDate)].f
            dgvPayments.SetCountFormat(
                nameof(SupplierPaymentAllocationItemResponse.Amount),
                nameof(SupplierPaymentAllocationItemResponse.PersonId),
                nameof(SupplierPaymentAllocationItemResponse.TotalDueAmount),
                nameof(SupplierPaymentAllocationItemResponse.RemainingAmount));

            // Date Format
            dgvPayments.Columns[nameof(SupplierPaymentAllocationItemResponse.PaymentDate)]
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
    }
}
