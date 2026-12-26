using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.MaterialIssueItem.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.PurchaseInvoices;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Inventory
{
    public partial class frmAddMaterialIssue : frmBase
    {
        private decimal _totalAmount = 0;
        private List<SelectedItemRequest> _selectedItems;
        private frmSelectItems _frmEditItems;
        public frmAddMaterialIssue()
        {
            InitializeComponent();
        }

        private void frmAddMaterialIssue_Load(object sender, EventArgs e)
        {
            SetDefaultValues();
        }
        private void SetComboboxesToDefault()
        {
            FillBuildingsInCombobox(cbBuildings, false);
            GetBuildingApartments();
        }

        private void SetDefaultValues()
        {
            SetComboboxesToDefault();
            lblTotalAmount.Text = 0.ToString();
            dtpIssueDate.Value = DateTime.UtcNow;
            txtNotes.Clear();
            btnSave.Enabled = false;
            lblCount.Text = 0.ToString();
        }

        private void GetBuildingApartments()
        {
            var apartments = _apartmentService.GetBuildingApartmentsLookUpItems(cbBuildings.MapLookUpValue());
            cbApartments.FillLookUpItems(apartments, Messages.SelectApartment_Optional);
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetBuildingApartments();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (_frmEditItems == null || _frmEditItems.IsDisposed)
            {
                _frmEditItems = new frmSelectItems(enAvailableItemsType.ForMaterialIssue);
                _frmEditItems.OnItemsSelected += RefreshMaterialsIssue;
                _frmEditItems.ShowDialog();
                return;
            }

            this.AcceptButton = btnSave;
            _frmEditItems.Show();
        }

        private void RefreshMaterialsIssue(object sender, frmSelectItems.ItemSelectedEventArgs e)
        {
            dgvMaterials.DataSource = e.SelectedItems;
            btnSave.Enabled = e.SelectedItems.Count > 0;
            _selectedItems = e.SelectedItems.ToList();
            RefreshMaterialsIssueDetails();
            lblCount.Text = dgvMaterials.Rows.Count.ToString("N0");
        }
        private void RefreshMaterialsIssueDetails()
        {
            decimal totalAmount = (decimal?)_selectedItems.Select(i => i.Quantity * i.UnitCost).Sum()??0;
            _totalAmount = totalAmount;
            lblTotalAmount.Text = _totalAmount.ToString("N0");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvMaterials.Rows.Count == 0)
            {
                MessageBox.Show(Messages.MaterialsMustBeSelected,
                    Messages.EmptyInvoiceCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var itemsRequest = _selectedItems.Select(i => new AddSelectedItemRequest
            {
                ItemId = i.ItemId,
                Quantity = i.Quantity,
                UnitCost = i.UnitCost 
            }).ToList();

            var request = new AddMaterialsIssueRequest
            {
                UserId = Session.User.UserId,
                Notes = txtNotes.Text.Trim(),
                Materials = itemsRequest
            };

            var addResponse = _materialIssueService.Add(request);
            if (!addResponse.IsSuccess)
            {
                MessageBox.Show(addResponse.Message,
                Messages.FailCaption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(addResponse.Message,
            Messages.SuccessCaption,
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
            btnSave.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvMaterials_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvMaterials.SetEnumFormatting(e);
        }

        private void dgvMaterials_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvMaterials.Columns.Count != 5)
                throw new Exception();

            dgvMaterials.Columns[nameof(SelectedItemRequest.ItemId)].Visible = false;

            dgvMaterials.Columns[nameof(SelectedItemRequest.ItemName)].HeaderText = Messages.ItemName;
            dgvMaterials.Columns[nameof(SelectedItemRequest.Quantity)].HeaderText = Messages.Quantity;
            dgvMaterials.Columns[nameof(SelectedItemRequest.UnitCost)].HeaderText = Messages.UnitCost;
            dgvMaterials.Columns[nameof(SelectedItemRequest.UnitCostAverage)].HeaderText = Messages.UnitCostAverage;

            dgvMaterials.Columns[nameof(SelectedItemRequest.UnitCost)].Width = 110;
            dgvMaterials.Columns[nameof(SelectedItemRequest.ItemName)].Width = 130;
            dgvMaterials.Columns[nameof(SelectedItemRequest.Quantity)].Width = 110;
            dgvMaterials.Columns[nameof(SelectedItemRequest.UnitCostAverage)].Width = 110;

            dgvMaterials.Columns[nameof(SelectedItemRequest.ItemName)].DisplayIndex = 0;
            dgvMaterials.Columns[nameof(SelectedItemRequest.UnitCost)].DisplayIndex = 1;
            dgvMaterials.Columns[nameof(SelectedItemRequest.Quantity)].DisplayIndex = 2;
            dgvMaterials.Columns[nameof(SelectedItemRequest.UnitCostAverage)].DisplayIndex = 3;

            dgvMaterials.SetDecimalFormat(
                nameof(SelectedItemRequest.UnitCost),
                nameof(SelectedItemRequest.Quantity));

            dgvMaterials.SetDecimalFormat(
                nameof(SelectedItemRequest.UnitCostAverage));
        }
    }
}
