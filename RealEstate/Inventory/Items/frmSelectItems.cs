using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.Items.Enums;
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

namespace RealEstate.PurchaseInvoices
{
    public partial class frmSelectItems : frmBase
    {
        public class ItemSelectedEventArgs : EventArgs
        {
            public BindingList<SelectedItemRequest> SelectedItems { get; set; }
        }
        public event EventHandler<ItemSelectedEventArgs> OnItemsSelected;
        private BindingList<SelectedItemRequest> _selectedItems = new BindingList<SelectedItemRequest>();
        private string _colSelect = "colSelect";
        private SearchAvailableItemsRequest _search = new SearchAvailableItemsRequest();
        private enAvailableItemsType _itemMode;
        public frmSelectItems(enAvailableItemsType itemsType)
        {
            InitializeComponent();
            _itemMode = itemsType;
        }
        private bool ValidateSelectedQuantities()
        {
            foreach (var item in _selectedItems)
            {
                if (item.Quantity <= 0)
                {
                    MessageBox.Show(Messages.InvalidQuantity);
                    return false;
                }

                if (item.UnitCost <= 0)
                {
                    MessageBox.Show(Messages.InvalidUnitCost);
                    return false;
                }
            }

            foreach (DataGridViewRow selectedRow in dgvSelectedItems.Rows)
            {
                long selectedItemId = Convert.ToInt64(selectedRow.Cells[nameof(SelectedItemRequest.ItemId)].Value);
                long? selectedPurchaseItemId = _itemMode == enAvailableItemsType.ForMaterialIssue ?
                    Convert.ToInt64(selectedRow.Cells[nameof(SelectedItemRequest.PurchaseItemId)].Value) : null;
                decimal selectedQuantity = Convert.ToDecimal(selectedRow.Cells[nameof(SelectedItemRequest.Quantity)].Value);

                var availableRow = _itemMode == enAvailableItemsType.ForPurchase ? dgvAvailableItems.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(r =>
                        Convert.ToInt64(r.Cells[nameof(AvailableForIssueItemResponse.ItemId)].Value) == selectedItemId) :
                       dgvAvailableItems.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(r =>
                        Convert.ToInt64(r.Cells[nameof(AvailableForIssueItemResponse.PurchaseItemId)].Value) == selectedPurchaseItemId);

                if (availableRow == null)
                    return false;

                if (_itemMode == enAvailableItemsType.ForMaterialIssue)
                {
                    decimal availableQuantity = Convert.ToDecimal(
                    availableRow.Cells[nameof(AvailableForIssueItemResponse.Quantity)].Value);
                    if (selectedQuantity > availableQuantity)
                    {
                        return false;
                    }
                }

            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren() || !ValidateSelectedQuantities())
                return;

            OnItemsSelected?.Invoke(this, new ItemSelectedEventArgs { SelectedItems = _selectedItems });
            this.Hide();
        }

        private void frmEditPurchaseInvoiceItems_Load(object sender, EventArgs e)
        {
            SetupAvailabelItemsDGV();
            SearchAvailableItems();
            cbCategory.FillComboBox<enItemCategory>(Messages.AllCategories);
            SetupSelectedItemsGrid();
        }

        private void SearchAvailableItems()
        {
            if (_itemMode == enAvailableItemsType.ForPurchase)
            {
                var availableItems = _itemService.SearchAvailableForPurchaseItems(_search);
                dgvAvailableItems.DataSource = availableItems;
            }
            else
            {
                var availableItems = _itemService.SearchAvailableForIssueItems(_search);
                dgvAvailableItems.DataSource = availableItems;
            }

            foreach (DataGridViewRow availableRow in dgvAvailableItems.Rows)
            {
                if (availableRow.IsNewRow)
                    continue;

                var chk = availableRow.Cells[_colSelect];
                if (_itemMode == enAvailableItemsType.ForPurchase)
                {
                    long availableItemId = Convert.ToInt64(availableRow.Cells
                        [nameof(AvailableForPurchaseItemResponse.ItemId)].Value);
                    chk.Value = _selectedItems.Any(i => i.ItemId == availableItemId);
                }
                else
                {
                    long availablePurchaseItemId = Convert.ToInt64(availableRow.Cells
                        [nameof(AvailableForIssueItemResponse.PurchaseItemId)].Value);
                    chk.Value = _selectedItems.Any(i => i.PurchaseItemId == availablePurchaseItemId);
                }
            }
            RefreshAvailableItemsCount();
        }

        private void SetupAvailabelItemsDGV()
        {
            if (dgvAvailableItems.Columns.Contains(_colSelect))
                return;

            var chk = new DataGridViewCheckBoxColumn
            {
                Name = _colSelect,
                HeaderText = Messages.Select,
                Width = 60,
                ReadOnly = false
            };

            dgvAvailableItems.Columns.Insert(0, chk);

            dgvAvailableItems.ReadOnly = false;
            dgvAvailableItems.AllowUserToAddRows = false;
            dgvAvailableItems.AllowUserToDeleteRows = false;

            foreach (DataGridViewColumn column in dgvAvailableItems.Columns)
            {
                column.ReadOnly = column.Name != _colSelect;
            }
        }

        private void RefreshAvailableItemsCount()
        {
            lblAvailableItemsCount.Text = dgvAvailableItems.Rows.Count.ToString("N0");
        }

        private void RefreshSelectedItemsCount(object sender, EventArgs e)
        {
            lblSelectedItemsCount.Text = dgvSelectedItems.Rows.Count.ToString("N0");
        }

        private void dgvAvailableItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvAvailableItems.Columns.Count != 8 && dgvAvailableItems.Columns.Count != 5 &&
                dgvAvailableItems.Columns.Count != 6 && dgvAvailableItems.Columns.Count != 7)
                throw new Exception();

            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.ItemId)].Visible = false;

            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.AvailableItemCategory)].HeaderText = Messages.Category;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.ItemName)].HeaderText = Messages.ItemName;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.Unit)].HeaderText = Messages.Unit;

            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.ItemName)].Width = 120;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.AvailableItemCategory)].Width = 120;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.Unit)].Width = 120;

            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.ItemName)].DisplayIndex = 0;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.AvailableItemCategory)].DisplayIndex = 1;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.Unit)].DisplayIndex = 2;
            if (_itemMode == enAvailableItemsType.ForMaterialIssue)
            {
                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.PurchaseItemId)].Visible = false;
                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.UnitCost)].HeaderText = Messages.UnitCostAverage;
                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.Quantity)].HeaderText = Messages.Quantity;

                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.UnitCost)].Width = 100;
                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.Quantity)].Width = 100;

                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.UnitCost)].DisplayIndex = 3;
                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.Quantity)].DisplayIndex = 4;

                dgvAvailableItems.SetDecimalFormat(
                  nameof(SelectedItemRequest.Quantity),
                  nameof(SelectedItemRequest.UnitCost));
            }
        }

        private void dgvSelectedItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvSelectedItems.Columns.Count != 5)
                throw new Exception();

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemId)].Visible = false;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.PurchaseItemId)].Visible = false;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)].HeaderText = Messages.Quantity;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)].HeaderText = Messages.ItemName;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].HeaderText = Messages.UnitCost;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)].Width = 100;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)].Width = 110;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].Width = 100;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)].DisplayIndex = 0;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].DisplayIndex = 1;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)].DisplayIndex = 2;

            dgvSelectedItems.SetDecimalFormat(
                nameof(SelectedItemRequest.Quantity),
                nameof(SelectedItemRequest.UnitCost)); 
        }

        private void dgvAvailableItems_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvAvailableItems.IsCurrentCellDirty)
            {
                dgvAvailableItems.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void SetupSelectedItemsGrid()
        {
            dgvSelectedItems.AutoGenerateColumns = true;

            dgvSelectedItems.AllowUserToAddRows = false;
            dgvSelectedItems.AllowUserToDeleteRows = true;

            dgvSelectedItems.ReadOnly = false;

            dgvSelectedItems.DataSource = _selectedItems;

            // Read Only Columns
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemId)]
                .ReadOnly = true;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)]
                .ReadOnly = true;

            // Editable Columns
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)]
                .ReadOnly = false;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)]
                .ReadOnly = _itemMode == enAvailableItemsType.ForMaterialIssue;

            dgvSelectedItems.RowStateChanged += RefreshSelectedItemsCount;
        }

        private void dgvAvailableItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvAvailableItems.Columns[e.ColumnIndex].Name != _colSelect)
                return;

            var row = dgvAvailableItems.Rows[e.RowIndex];

            long itemId = Convert.ToInt64(row.Cells[nameof(SelectedItemRequest.ItemId)].Value);
            long? purchaseItemId = _itemMode == enAvailableItemsType.ForMaterialIssue ?
                Convert.ToInt64(row.Cells[nameof(SelectedItemRequest.PurchaseItemId)].Value) : null;

            bool isSelected = Convert.ToBoolean(
                row.Cells[_colSelect].Value);

            if (isSelected)
            {
                // منع إضافة نفس الصنف مرتين
                bool exists = _selectedItems
                    .Any(x => _itemMode == enAvailableItemsType.ForPurchase ?
                         x.ItemId == itemId : x.PurchaseItemId == purchaseItemId);

                if (!exists)
                {
                    var item = new SelectedItemRequest
                    {
                        ItemId = itemId,
                        ItemName = row.Cells[nameof(AvailableForPurchaseItemResponse.ItemName)].Value?.ToString(),
                    };
                    if (_itemMode == enAvailableItemsType.ForMaterialIssue)
                    {
                        item.PurchaseItemId = purchaseItemId;
                        item.UnitCost = (decimal)row.Cells[nameof(AvailableForIssueItemResponse.UnitCost)].Value;
                        item.Quantity = (decimal)row.Cells[nameof(AvailableForIssueItemResponse.Quantity)].Value;
                    }
                    else
                    {
                        item.PurchaseItemId= null;
                        item.UnitCost = 1;
                        item.Quantity = 1;
                    }
                    _selectedItems.Add(item);
                }

            }
            else
            {
                // حذف الصنف من القائمة
                var selectedItem = _selectedItems
                    .FirstOrDefault(x => x.ItemId == itemId);

                if (selectedItem != null)
                    _selectedItems.Remove(selectedItem);
            }
        }

        private void dgvSelectedItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvSelectedItems.Columns[e.ColumnIndex].Name != _colSelect)
                return;

            var row = dgvSelectedItems.Rows[e.RowIndex];

            long itemId = Convert.ToInt64(row.Cells[nameof(SelectedItemRequest.ItemId)].Value);
            long? purchaseItemId = _itemMode == enAvailableItemsType.ForMaterialIssue ?
                Convert.ToInt64(row.Cells[nameof(SelectedItemRequest.PurchaseItemId)].Value) : null;
            bool exists = _selectedItems
                .Any(x => _itemMode == enAvailableItemsType.ForPurchase ?
                     x.ItemId == itemId : x.PurchaseItemId == purchaseItemId);
            if (!exists)
                return;

            var item = _selectedItems.FirstOrDefault(i => i.ItemId == itemId);
            item.Quantity = (decimal)row.Cells[nameof(SelectedItemRequest.Quantity)].Value;
        }

        private void dgvSelectedItems_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            string columnName = dgvSelectedItems.Columns[e.ColumnIndex].Name;

            if (columnName == nameof(SelectedItemRequest.Quantity) ||
                columnName == nameof(SelectedItemRequest.UnitCost))
            {
                if (_itemMode == enAvailableItemsType.ForMaterialIssue)
                {
                    long itemId = Convert.ToInt64(
                        dgvSelectedItems.CurrentRow.Cells[nameof(SelectedItemRequest.ItemId)].Value);

                    decimal selectedQuantity = Convert.ToDecimal(
                        dgvSelectedItems.CurrentRow.Cells[nameof(SelectedItemRequest.Quantity)].Value);

                    var availableRow = dgvAvailableItems.Rows
                        .Cast<DataGridViewRow>()
                        .FirstOrDefault(r =>
                            Convert.ToInt64(r.Cells[nameof(AvailableForIssueItemResponse.ItemId)].Value) == itemId);

                    if (availableRow == null)
                        return;

                    decimal availableQuantity = Convert.ToDecimal(
                        availableRow.Cells[nameof(AvailableForIssueItemResponse.Quantity)].Value);

                    if (selectedQuantity > availableQuantity)
                    {
                        errorProvider1.SetError(dgvSelectedItems, Messages.InvalidQuantity);
                        return;
                    }
                }

                if (!decimal.TryParse(e.FormattedValue?.ToString(), out decimal value))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(dgvSelectedItems, Messages.InvalidNumber);
                    return;
                }

                if (columnName == nameof(SelectedItemRequest.Quantity) && value <= 0)
                {
                    e.Cancel = true;
                    errorProvider1.SetError(dgvSelectedItems, Messages.InvalidQuantity);
                    return;
                }

                if (columnName == nameof(SelectedItemRequest.UnitCost) && value <= 0)
                {
                    e.Cancel = true;
                    errorProvider1.SetError(dgvSelectedItems, Messages.InvalidUnitCost);
                    return;
                }
            }
            e.Cancel = false;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _search.ItemName = txtFilterValue.Text.Trim();
            SearchAvailableItems();

        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            _search.Category = cbCategory.MapEnumValue<enItemCategory>();
            SearchAvailableItems();
        }

        private void dgvAvailableItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvAvailableItems.SetEnumFormatting(e);
        }

        private void dgvSelectedItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvSelectedItems.SetEnumFormatting(e);
        }
    }
}
