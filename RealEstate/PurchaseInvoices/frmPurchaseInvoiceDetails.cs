using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.People;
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

namespace RealEstate.PurchaseInvoices
{
    public partial class frmPurchaseInvoiceDetails : frmBase
    {
        private long _invoiceId;
        private long? _personId;
        public frmPurchaseInvoiceDetails(long invoiceId)
        {
            InitializeComponent();
            _invoiceId = invoiceId;
            _personId = _purchaseInvoiceService.GetPersonId(invoiceId);
        }

        private void frmPurchaseInvoiceDetails_Load(object sender, EventArgs e)
        {
            var invoice = _purchaseInvoiceService.GetInvoiceDetails(_invoiceId);
            LoadData(invoice);
            dgvInvoiceItems.DataSource = invoice.Items;
            lblCount.Text = dgvInvoiceItems.Rows.Count.ToString("N0");
            llAddPayment.Enabled = invoice.TotalPaid < invoice.FinalTotalDueAmount;
            llPersonDetails.Enabled = _personId.HasValue;
        }

        private void LoadData(GetInvoiceDetailsResponse invoice)
        {
            lblAdditionalCosts.Text = invoice.AdditionalCosts.ToString("N0");
            lblDiscountAmount.Text = invoice.DiscountAmount.ToString("N0");
            lblFinalTotalAmount.Text = invoice.FinalTotalDueAmount.ToString("N0");
            lblInvoiceDate.Text = invoice.InvoiceDate.ToString();
            lblPaidAmount.Text = invoice.TotalPaid.ToString("N0");
            lblTotalDueAmount.Text = invoice.TotalDueAmount.ToString("N0");
            lblNotes.Text = invoice.Notes;
        }

        private void llAddPayment_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddSupplierPayment frm = new frmAddSupplierPayment(_invoiceId, frmAddSupplierPayment.enMode.Invoice);
            frm.ShowDialog();
            frmPurchaseInvoiceDetails_Load(sender, e);
        }

        private void llPersonDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails(_personId.Value);
            frm.ShowDialog();
            frmPurchaseInvoiceDetails_Load(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvInvoiceItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvInvoiceItems.SetEnumFormatting(e);
        }

        private void dgvInvoiceItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvInvoiceItems.Columns.Count != 6)
                throw new Exception();

            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemId)].Visible = false;

            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemName)].HeaderText = Messages.ItemName;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.Quantity)].HeaderText = Messages.Quantity;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.UnitCost)].HeaderText = Messages.UnitCost;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemCategory)].HeaderText = Messages.Category;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemUnit)].HeaderText = Messages.Unit; 

            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.UnitCost)].Width = 110;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemName)].Width = 130;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.Quantity)].Width = 110;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemCategory)].Width = 110;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemUnit)].Width = 110;
             
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemName)].DisplayIndex = 0;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemCategory)].DisplayIndex = 1;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.ItemUnit)].DisplayIndex = 2;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.UnitCost)].DisplayIndex = 3;
            dgvInvoiceItems.Columns[nameof(InvoiceItemResponse.Quantity)].DisplayIndex = 4;

            dgvInvoiceItems.SetCountFormat(
                nameof(SelectedItemRequest.UnitCost),
                nameof(SelectedItemRequest.Quantity));
        }
    }
}
