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
    public partial class frmEditPurchaseInvoiceItems : frmBase
    {
        public class ItemSelectedEventArgs : EventArgs
        {
            public BindingList<SelectedItemRequest> SelectedItems { get; set; }
        }
        public event EventHandler<ItemSelectedEventArgs> OnItemsSelected;
        private BindingList<SelectedItemRequest> _selectedItems= new BindingList<SelectedItemRequest>();
        private string _colSelect = "colSelect";
        private SearchAvailableItemsRequest _search=new SearchAvailableItemsRequest();
        public frmEditPurchaseInvoiceItems()
        {
            InitializeComponent();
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
            SetupAvailabelItemsGrid();  
            SearchAvailableItems();
            cbCategory.FillComboBox<enItemCategory>(Messages.AllCategories);
            SetupSelectedItemsGrid();
        }

        private void SearchAvailableItems()
        {
            var availableItems = _itemService.SearchAvailableItems(_search); 
            dgvAvailableItems.DataSource = availableItems;

            foreach (DataGridViewRow availableRow in dgvAvailableItems.Rows)
            {
                if (availableRow.IsNewRow)
                    continue;

                long availableItemId = Convert.ToInt64(
                    availableRow.Cells[nameof(AvailableItemResponse.ItemId)].Value); 
                var chk = availableRow.Cells[_colSelect]; 
                chk.Value = _selectedItems.Any(i => i.ItemId == availableItemId);
            }
            RefreshAvailableItemsCount(); 
        }

        private void SetupAvailabelItemsGrid()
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

        private void RefreshSelectedItemsCount(object sender,EventArgs e)
        {
            lblSelectedItemsCount.Text = dgvSelectedItems.Rows.Count.ToString("N0");
        }

        private void dgvAvailableItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvAvailableItems.Columns.Count != 5 && dgvAvailableItems.Columns.Count != 4)
                throw new Exception();

            dgvAvailableItems.Columns[nameof(AvailableItemResponse.ItemId)].Visible = false;

            dgvAvailableItems.Columns[nameof(AvailableItemResponse.Category)].HeaderText = Messages.Category;
            dgvAvailableItems.Columns[nameof(AvailableItemResponse.ItemName)].HeaderText = Messages.ItemName;
            dgvAvailableItems.Columns[nameof(AvailableItemResponse.Unit)].HeaderText = Messages.Unit;

            dgvAvailableItems.Columns[nameof(AvailableItemResponse.ItemName)].Width = 120;
            dgvAvailableItems.Columns[nameof(AvailableItemResponse.Category)].Width = 120;
            dgvAvailableItems.Columns[nameof(AvailableItemResponse.Unit)].Width = 120;

            dgvAvailableItems.Columns[nameof(AvailableItemResponse.ItemName)].DisplayIndex = 0;
            dgvAvailableItems.Columns[nameof(AvailableItemResponse.Category)].DisplayIndex = 1;
            dgvAvailableItems.Columns[nameof(AvailableItemResponse.Unit)].DisplayIndex = 2;
        }

        private void dgvSelectedItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvSelectedItems.Columns.Count != 4)
                throw new Exception();

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemId)].Visible = false;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)].HeaderText = Messages.Quantity;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)].HeaderText = Messages.ItemName;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].HeaderText = Messages.UnitCost;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)].Width = 100;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)].Width = 110;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].Width = 100;

            dgvSelectedItems.Columns[nameof(SelectedItemRequest.ItemName)].DisplayIndex = 0;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.UnitCost)].DisplayIndex = 1;
            dgvSelectedItems.Columns[nameof(SelectedItemRequest.Quantity)].DisplayIndex = 2;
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
                    _selectedItems.Add(new SelectedItemRequest
                    {
                        ItemId = itemId,
                        ItemName = row.Cells[nameof(AvailableItemResponse.ItemName)].Value?.ToString(),
                        Quantity = 1,
                        UnitCost = 0
                    });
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
