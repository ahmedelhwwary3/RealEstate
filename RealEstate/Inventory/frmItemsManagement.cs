using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.Items.Enums;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.User.DTOs;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using DataAccessLayer.Repositories.Users.Enums;
using RealEstate.Global.Helpers;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstate.Inventory
{
    public partial class frmItemsManagement : frmBase
    {
        private SearchItemsRequest _search = new SearchItemsRequest();
        public frmItemsManagement()
        {
            InitializeComponent();
        }

        private void frmItemsManagement_Load(object sender, EventArgs e)
        {
            SetComboboxesAsDefault();
            SearchItems();
        }

        private void RefreshCount()
        {
            lblCount.Text = dgvItems.Rows.Count.ToString("N0");
        }

        private void SearchItems()
        {
            var items = _itemService.SearchItems(_search);
            dgvItems.DataSource = items;
            RefreshCount();
        }

        private void SetComboboxesAsDefault()
        {
            cbCategory.FillComboBox<enItemCategory>(Messages.AllCategories);
            cbStatus.FillComboBox<enActivityStatus>(Messages.AllStatuses);

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchItems();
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

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvItems.CurrentRow.Cells;
            long itemId = (long)cells[nameof(ItemResponse.ItemId)].Value;
            frmItemDetails frm = new frmItemDetails(itemId);
            frm.ShowDialog();
            frmItemsManagement_Load(sender, e);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvItems.CurrentRow.Cells;
            long itemId = (long)cells[nameof(ItemResponse.ItemId)].Value;
            frmAddEditItem frm = new frmAddEditItem(itemId);
            frm.ShowDialog();
            frmItemsManagement_Load(sender, e);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvItems.CurrentRow.Cells;
            long itemId = (long)cells[nameof(ItemResponse.ItemId)].Value;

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

        private void btnAddNewReciept_Click(object sender, EventArgs e)
        {
            frmAddEditItem frm = new frmAddEditItem();
            frm.ShowDialog();
            frmItemsManagement_Load(sender, e);
        }

        private void dgvItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvItems.SetEnumFormatting(e);
        }

        private void dgvItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvItems.Columns.Count != 11)
                throw new Exception();

            dgvItems.Columns[nameof(ItemResponse.ItemId)].Visible = false;

            dgvItems.Columns[nameof(ItemResponse.Item_Category)].HeaderText = Messages.Category;
            dgvItems.Columns[nameof(ItemResponse.IsActive)].HeaderText = Messages.IsActive;
            dgvItems.Columns[nameof(ItemResponse.ItemName)].HeaderText = Messages.ItemName;
            dgvItems.Columns[nameof(ItemResponse.MinimumStock)].HeaderText = Messages.MinimumStock;
            dgvItems.Columns[nameof(ItemResponse.Item_Unit)].HeaderText = Messages.Unit;
            dgvItems.Columns[nameof(ItemResponse.MaterialIssuedItemsQuantity)].HeaderText = Messages.MaterialIssuedItemsQuantity;
            dgvItems.Columns[nameof(ItemResponse.InventoryStockQuantity)].HeaderText = Messages.InventoryStockQuantity;
            dgvItems.Columns[nameof(ItemResponse.PurchaseUnitCostAvg)].HeaderText = Messages.PurchaseUnitCostAvg;
            dgvItems.Columns[nameof(ItemResponse.PurchaseUnitCostMin)].HeaderText = Messages.PurchaseUnitCostMin;
            dgvItems.Columns[nameof(ItemResponse.PurchaseUnitCostMax)].HeaderText = Messages.PurchaseUnitCostMax;

            dgvItems.Columns[nameof(ItemResponse.Item_Category)].Width = 110;
            dgvItems.Columns[nameof(ItemResponse.IsActive)].Width = 80;
            dgvItems.Columns[nameof(ItemResponse.ItemName)].Width = 120;
            dgvItems.Columns[nameof(ItemResponse.MinimumStock)].Width = 90;
            dgvItems.Columns[nameof(ItemResponse.Item_Unit)].Width = 110;
            dgvItems.Columns[nameof(ItemResponse.MaterialIssuedItemsQuantity)].Width = 120;
            dgvItems.Columns[nameof(ItemResponse.InventoryStockQuantity)].Width = 120;
            dgvItems.Columns[nameof(ItemResponse.PurchaseUnitCostMin)].Width = 120;
            dgvItems.Columns[nameof(ItemResponse.PurchaseUnitCostMax)].Width = 120;

            dgvItems.Columns[nameof(ItemResponse.ItemName)].DisplayIndex = 0;
            dgvItems.Columns[nameof(ItemResponse.Item_Unit)].DisplayIndex = 1;
            dgvItems.Columns[nameof(ItemResponse.Item_Category)].DisplayIndex = 2;
            dgvItems.Columns[nameof(ItemResponse.MinimumStock)].DisplayIndex = 3;
            dgvItems.Columns[nameof(ItemResponse.IsActive)].DisplayIndex = 4;
            dgvItems.Columns[nameof(ItemResponse.PurchaseUnitCostAvg)].DisplayIndex = 5;
            dgvItems.Columns[nameof(ItemResponse.PurchaseUnitCostMin)].DisplayIndex = 6;
            dgvItems.Columns[nameof(ItemResponse.PurchaseUnitCostMax)].DisplayIndex = 7;
            dgvItems.Columns[nameof(ItemResponse.MaterialIssuedItemsQuantity)].DisplayIndex = 8;
            dgvItems.Columns[nameof(ItemResponse.InventoryStockQuantity)].DisplayIndex = 9;

            dgvItems.SetCountFormat(
                nameof(ItemResponse.MinimumStock),
                nameof(ItemResponse.InventoryStockQuantity),
                nameof(ItemResponse.MaterialIssuedItemsQuantity),
                nameof(ItemResponse.PurchaseUnitCostAvg),
                nameof(ItemResponse.PurchaseUnitCostMin),
                nameof(ItemResponse.PurchaseUnitCostMax));
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvItems);
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddItem.PerformClick();
        }

        private void activationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvItems.CurrentRow.Cells;
            long itemId = (long)cells[nameof(ItemResponse.ItemId)].Value;
            bool isActive = (bool)cells[nameof(ItemResponse.IsActive)].Value;
            if (MessageBox.Show(
                 isActive ? Messages.ConfirmDeactivateItemText : Messages.ConfirmActivateItemText,
                 isActive ? Messages.ConfirmDeactivateCaption : Messages.ConfirmActivateCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _itemService.ChangeActivityStatus(itemId);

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
            deleteToolStripMenuItem.Enabled = Session.User.UserType == enUserType.Admin;
            activationToolStripMenuItem.Text = isActive ? Messages.Deactivate : Messages.Activate;
        }
    }
}
