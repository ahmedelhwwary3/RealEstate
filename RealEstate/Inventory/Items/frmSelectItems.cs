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
        private BindingList<SelectedItemRequest> _selectedItems= new BindingList<SelectedItemRequest>();
        private string _colSelect = "colSelect";
        private SearchAvailableItemsRequest _search=new SearchAvailableItemsRequest();
        private enAvailableItemsType _itemMode;
        public frmSelectItems(enAvailableItemsType itemsType)
        {
            InitializeComponent();
            _itemMode = itemsType; 
        }
        private bool ValidateSelectedItems()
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
                    return false;

                decimal availableQuantity = Convert.ToDecimal(
                    availableRow.Cells[nameof(AvailableForIssueItemResponse.Quantity)].Value);

                if (selectedQuantity > availableQuantity)
                {
                    return false;
                }

            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        { 
            if (!this.ValidateChildren()|| !ValidateSelectedItems())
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

                long availableItemId = Convert.ToInt64(
                    availableRow.Cells[nameof(AvailableForPurchaseItemResponse.ItemId)].Value); 
                var chk = availableRow.Cells[_colSelect]; 
                chk.Value = _selectedItems.Any(i => i.ItemId == availableItemId);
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
                column.ReadOnly = column.Name != _colSelect && 
                    column.Name != nameof(SelectedItemRequest.UnitCostAverage);
            }
        }

        private void RefreshAvailableItemsCount()
        {
            lblAvailableItemsCount.Text = dgvAvailableItems.Rows.Count.ToString("N0");
        }

        private void RefreshSelectedItemsCount(object sender,EventArgs e)
        {
            lblSelectedItemsCount.Text = dgvSelectedItems.Rows.Count.ToString("N0");
        }

        private void dgvAvailableItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (  dgvAvailableItems.Columns.Count !=4 && dgvAvailableItems.Columns.Count != 5 &&
                dgvAvailableItems.Columns.Count != 6 && dgvAvailableItems.Columns.Count != 7)
                throw new Exception();

            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.ItemId)].Visible = false;

            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.Category)].HeaderText = Messages.Category;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.ItemName)].HeaderText = Messages.ItemName;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.Unit)].HeaderText = Messages.Unit; 

            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.ItemName)].Width = 120;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.Category)].Width = 120;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.Unit)].Width = 120; 

            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.ItemName)].DisplayIndex = 0;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.Category)].DisplayIndex = 1;
            dgvAvailableItems.Columns[nameof(AvailableForPurchaseItemResponse.Unit)].DisplayIndex = 2;
            if (_itemMode == enAvailableItemsType.ForMaterialIssue)
            {
                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.UnitCostAverage)].HeaderText = Messages.UnitCostAverage;
                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.Quantity)].HeaderText = Messages.Quantity; 

                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.UnitCostAverage)].Width = 100;
                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.Quantity)].Width = 100; 

                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.UnitCostAverage)].DisplayIndex = 3;
                dgvAvailableItems.Columns[nameof(AvailableForIssueItemResponse.Quantity)].DisplayIndex = 4; 
            }
        }

        private void dgvSelectedItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvSelectedItems.Columns.Count != 5)
                throw new Exception();

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemId)].Visible = false;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCostAverage)].Visible = _itemMode==enAvailableItemsType.ForMaterialIssue;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].Visible = _itemMode == enAvailableItemsType.ForPurchase;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)].HeaderText = Messages.Quantity;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)].HeaderText = Messages.ItemName;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].HeaderText = Messages.UnitCost;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)].Width = 100;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)].Width = 110;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].Width = 100;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)].DisplayIndex = 0;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].DisplayIndex = 1;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)].DisplayIndex = 2;

            dgvSelectedItems.SetCountFormat(nameof(SelectedItemRequest.Quantity));
            dgvSelectedItems.SetDecimalFormat(
                nameof(SelectedItemRequest.UnitCost));

            if (_itemMode == enAvailableItemsType.ForMaterialIssue)
            { 
                dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCostAverage)].HeaderText = Messages.UnitCostAverage;
                dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCostAverage)].Width = 100;
                dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCostAverage)].DisplayIndex = 3;
                dgvSelectedItems.SetDecimalFormat(  
                nameof(SelectedItemRequest.UnitCostAverage));
            }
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

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCostAverage)]
               .ReadOnly = true;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)]
                .ReadOnly = true;

            // Editable Columns
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)]
                .ReadOnly = false;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)]
                .ReadOnly = false; 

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

            bool isSelected = Convert.ToBoolean(
                row.Cells[_colSelect].Value);

            if (isSelected)
            {
                // منع إضافة نفس الصنف مرتين
                bool exists = _selectedItems.Any(x => x.ItemId == itemId);

                if (!exists)
                {
                    var item = new SelectedItemRequest
                    {
                        ItemId = itemId,
                        ItemName = row.Cells[nameof(AvailableForPurchaseItemResponse.ItemName)].Value?.ToString(),
                        Quantity = 1
                    };
                    if (_itemMode == enAvailableItemsType.ForMaterialIssue)
                    {
                        item.UnitCostAverage = (decimal)row.Cells[nameof(SelectedItemRequest.UnitCostAverage)].Value ;
                    }
                    else
                    {
                        item.UnitCost = (decimal)row.Cells[nameof(SelectedItemRequest.UnitCost)].Value;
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
    }
}
