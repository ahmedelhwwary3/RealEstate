using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.Items.Enums;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using DataAccessLayer.Repositories.Purchases.DTOs;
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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Inventory
{
    public partial class frmPurchasedItemsManagement : frmBase
    {
        private SearchPurchasedItemsRequest _search = new SearchPurchasedItemsRequest();
        public frmPurchasedItemsManagement()
        {
            InitializeComponent();
        }

        private void frmPurchasedItemsManagement_Load(object sender, EventArgs e)
        {
            SetComboboxesAsDefault();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchItems();
        }

        private GetPeriodResponse GetPeriod()
        {
            var period = _purchaseInvoiceItemService.GetPeriod(new GetPurchasedItemsPeriodRequest
            {
                Category = cbCategory.MapEnumValue<enItemCategory>(),
                SearchText = txtFilterValue.Text.Trim()
            });
            return period;
        }

        private void SetComboboxesAsDefault()
        {
            cbCategory.FillComboBox<enItemCategory>(Messages.AllCategories);
            cbStatus.FillComboBox<enActivityStatus>(Messages.AllStatuses);

        }

        private void SearchItems()
        {
            var items = _purchaseService.SearchItems(_search);
            dgvItems.DataSource = items;
            RefreshCount();
        }

        private void RefreshCount()
        {
            lblCount.Text = dgvItems.Rows.Count.ToString("N0");
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            frmAddPurchaseInvoice frm = new frmAddPurchaseInvoice();
            frm.ShowDialog();
            frmPurchasedItemsManagement_Load(sender, e);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchItems();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvItems);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _search.SearchText = txtFilterValue.Text.Trim();
            SearchItems();
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            _search.Category = cbCategory.MapEnumValue<enItemCategory>();
            SearchItems();
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _search.IsActive = cbStatus.MapActivityStatus();
            SearchItems();
        }

        private void dtpMin_ValueChanged(object sender, EventArgs e)
        {
            _search.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            SearchItems();
        }

        private void dtpMax_ValueChanged(object sender, EventArgs e)
        {
            _search.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            SearchItems();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddInvoice.PerformClick();
        }

        private void invoiceDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvItems.CurrentRow.Cells;
            long invoiceId = (long)cells[nameof(PurchasedItemResponse.PurchaseInvoiceId)].Value;
            frmPurchaseInvoiceDetails frm = new frmPurchaseInvoiceDetails(invoiceId);
            frm.ShowDialog();
            frmPurchasedItemsManagement_Load(sender, e);
        }

        private void dgvItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvItems.SetEnumFormatting(e);
        }

        private void dgvItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvItems.Columns.Count != 14)
                throw new Exception();

            dgvItems.Columns[nameof(PurchasedItemResponse.PurchaseInvoiceItemId)].Visible = false;
            dgvItems.Columns[nameof(PurchasedItemResponse.PurchaseInvoiceId)].Visible = false;
            dgvItems.Columns[nameof(PurchasedItemResponse.ItemId)].Visible = false;

            dgvItems.Columns[nameof(PurchasedItemResponse.ItemName)].HeaderText = Messages.ItemName;
            dgvItems.Columns[nameof(PurchasedItemResponse.Category)].HeaderText = Messages.Category;
            dgvItems.Columns[nameof(PurchasedItemResponse.Unit)].HeaderText = Messages.Unit;
            dgvItems.Columns[nameof(PurchasedItemResponse.Quantity)].HeaderText = Messages.Quantity;
            dgvItems.Columns[nameof(PurchasedItemResponse.UnitCost)].HeaderText = Messages.UnitCost;
            dgvItems.Columns[nameof(PurchasedItemResponse.LineTotal)].HeaderText = Messages.LineTotal;
            dgvItems.Columns[nameof(PurchasedItemResponse.PurchaseDate)].HeaderText = Messages.PurchaseDate;
            dgvItems.Columns[nameof(PurchasedItemResponse.InvoiceNumber)].HeaderText = Messages.InvoiceNumber;
            dgvItems.Columns[nameof(PurchasedItemResponse.SupplierName)].HeaderText = Messages.SupplierName;
            dgvItems.Columns[nameof(PurchasedItemResponse.SupplierId)].HeaderText = Messages.SupplierId;
            dgvItems.Columns[nameof(PurchasedItemResponse.IsActive)].HeaderText = Messages.IsActive;

            dgvItems.Columns[nameof(PurchasedItemResponse.ItemName)].Width = 120;
            dgvItems.Columns[nameof(PurchasedItemResponse.Category)].Width = 110;
            dgvItems.Columns[nameof(PurchasedItemResponse.Unit)].Width = 100;
            dgvItems.Columns[nameof(PurchasedItemResponse.Quantity)].Width = 90;
            dgvItems.Columns[nameof(PurchasedItemResponse.UnitCost)].Width = 110;
            dgvItems.Columns[nameof(PurchasedItemResponse.LineTotal)].Width = 120;
            dgvItems.Columns[nameof(PurchasedItemResponse.PurchaseDate)].Width = 110;
            dgvItems.Columns[nameof(PurchasedItemResponse.InvoiceNumber)].Width = 120;
            dgvItems.Columns[nameof(PurchasedItemResponse.SupplierName)].Width = 120;
            dgvItems.Columns[nameof(PurchasedItemResponse.SupplierId)].Width = 80;
            dgvItems.Columns[nameof(PurchasedItemResponse.IsActive)].Width = 80;

            dgvItems.Columns[nameof(PurchasedItemResponse.ItemName)].DisplayIndex = 0;
            dgvItems.Columns[nameof(PurchasedItemResponse.Category)].DisplayIndex = 1;
            dgvItems.Columns[nameof(PurchasedItemResponse.Unit)].DisplayIndex = 2;
            dgvItems.Columns[nameof(PurchasedItemResponse.Quantity)].DisplayIndex = 3;
            dgvItems.Columns[nameof(PurchasedItemResponse.UnitCost)].DisplayIndex = 4;
            dgvItems.Columns[nameof(PurchasedItemResponse.LineTotal)].DisplayIndex = 5;
            dgvItems.Columns[nameof(PurchasedItemResponse.PurchaseDate)].DisplayIndex = 6;
            dgvItems.Columns[nameof(PurchasedItemResponse.InvoiceNumber)].DisplayIndex = 7;
            dgvItems.Columns[nameof(PurchasedItemResponse.SupplierName)].DisplayIndex = 8;
            dgvItems.Columns[nameof(PurchasedItemResponse.SupplierId)].DisplayIndex = 9;
            dgvItems.Columns[nameof(PurchasedItemResponse.IsActive)].DisplayIndex = 10;

            dgvItems.Columns[nameof(PurchasedItemResponse.PurchaseDate)]
                .DefaultCellStyle.Format = GlobalFormats.DataGridViewDate;

            dgvItems.SetCountFormat(
                nameof(PurchasedItemResponse.Quantity),
                nameof(PurchasedItemResponse.UnitCost),
                nameof(PurchasedItemResponse.LineTotal),
                nameof(PurchasedItemResponse.SupplierId));

        }

        private void cmsItems_Opening(object sender, CancelEventArgs e)
        {
            if (dgvItems.Rows.Count == 0 || dgvItems.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            var cells = dgvItems.CurrentRow.Cells;
            bool isActive = (bool)cells[nameof(ItemResponse.IsActive)].Value;
            deleteItemToolStripMenuItem.Enabled = Session.User.UserType == enUserType.Admin;
        }

        private void addItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditItem frm = new frmAddEditItem();
            frm.ShowDialog();
            frmPurchasedItemsManagement_Load(sender, e);
        }

        private void deleteItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvItems.CurrentRow.Cells;
            long itemId = (long)cells[nameof(PurchasedItemResponse.ItemId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeleteItemText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _itemService.Delete(itemId, Session.User.UserId);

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
            SearchItems();
        }

        private void deleteInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvItems.CurrentRow.Cells;
            long invoiceId = (long)cells[nameof(PurchasedItemResponse.PurchaseInvoiceId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeleteInvoiceWithPaymentsText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _purchaseInvoiceService.DeleteWithPaymentsAndItems(invoiceId, Session.User.UserId);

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
            SearchItems();
        }
          
        private void editItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvItems.CurrentRow.Cells;
            long itemId = (long)cells[nameof(PurchasedItemResponse.ItemId)].Value;
            frmAddEditItem frm = new frmAddEditItem(itemId);
            frm.ShowDialog();
            frmPurchasedItemsManagement_Load(sender, e);
        }

        private void itemDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvItems.CurrentRow.Cells;
            long itemId = (long)cells[nameof(PurchasedItemResponse.ItemId)].Value;
            frmItemDetails frm = new frmItemDetails(itemId);
            frm.ShowDialog();
            frmPurchasedItemsManagement_Load(sender, e);
        }
    }
}
