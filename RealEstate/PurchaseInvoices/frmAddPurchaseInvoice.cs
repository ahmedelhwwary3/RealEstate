using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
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

namespace RealEstate.PurchaseInvoices
{
    public partial class frmAddPurchaseInvoice : frmBase
    {
        private long _personId;
        private frmSelectItems _frmEditItems;
        private List<SelectedItemRequest> _selectedItems;
        private enum enTabIndex
        {
            Person = 0, Invoice = 1
        }
        private decimal _totalAmount = 0;
        public frmAddPurchaseInvoice()
        {
            InitializeComponent();
        }
        private void ctrlSearchPerson1_OnPersonFound(object sender, RealEstate.People.Controls.ctrlSearchPerson.PersonFoundEventArgs e)
        {
            btnNext.Enabled = true;
            tpInvoice.Enabled = true;
            this.AcceptButton = btnNext;
            _personId = e.PersonId;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tcContract.SelectedIndex = (int)enTabIndex.Invoice;
            this.AcceptButton = btnAddItem;
        }

        private void frmAddPurchaseInvoice_Load(object sender, EventArgs e)
        {
            btnNext.Enabled = false;
            btnSave.Enabled = false;
            tpInvoice.Enabled = false;
            this.AcceptButton = ctrlSearchPerson1.SearchButton;
            SetDefaultValues();
        }

        private void SetDefaultValues()
        {
            dtpInvoiceDate.Value = DateTime.UtcNow;
            lblFinalTotalAmount.Text = 0.ToString();
            lblTotalAmount.Text = 0.ToString();
            txtAdditionalCosts.Clear();
            txtDiscountAmount.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvInvoiceItems.Rows.Count == 0)
            {
                MessageBox.Show(Messages.EmptyInvoiceText,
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

            var request = new AddPurchaseInvoiceRequest
            {
                AddtionalCosts = Convert.ToDecimal(txtAdditionalCosts.Text.Trim()),
                DiscountAmount = Convert.ToDecimal(txtDiscountAmount.Text.Trim()),
                InvoiceDate = DateOnly.FromDateTime(dtpInvoiceDate.Value),
                UserId = Session.User.UserId,
                PersonId = _personId,
                Notes = txtNotes.Text.Trim(),
                InvoiceItems = itemsRequest
            };

            var addResponse = _purchaseInvoiceService.Add(request);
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
            tcContract.Enabled = false;

        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (_frmEditItems == null || _frmEditItems.IsDisposed)
            {
                _frmEditItems = new frmSelectItems(enAvailableItemsType.ForPurchase);
                _frmEditItems.OnItemsSelected += RefreshInvoiceItems;
                _frmEditItems.ShowDialog();
                return;
            }

            this.AcceptButton = btnSave;
            _frmEditItems.Show();
        }

        private void RefreshInvoiceItems(object sender, frmSelectItems.ItemSelectedEventArgs e)
        {
            dgvInvoiceItems.DataSource = e.SelectedItems; 
            btnSave.Enabled = e.SelectedItems.Count>0;
            _selectedItems = e.SelectedItems.ToList();
            RefreshInvoiceDetails();
            lblCount.Text = dgvInvoiceItems.Rows.Count.ToString("N0");
        }

        private void RefreshInvoiceDetails()
        {
            decimal totalAmount = (decimal?)_selectedItems.Select(i => i.Quantity * i.UnitCost).Sum()??0;
            _totalAmount = totalAmount;
            lblTotalAmount.Text = _totalAmount.ToString("N0");

            RefreshFinalTotalAmount();
        }

        private void RefreshFinalTotalAmount()
        {
            decimal additionalCosts = string.IsNullOrEmpty(txtAdditionalCosts.Text.Trim()) ? 0 :
                Convert.ToDecimal(txtAdditionalCosts.Text.Trim());
            decimal discountAmount = string.IsNullOrEmpty(txtDiscountAmount.Text.Trim()) ? 0 :
               Convert.ToDecimal(txtDiscountAmount.Text.Trim());
            decimal finalTotalAmount = _totalAmount + additionalCosts - discountAmount;
            lblFinalTotalAmount.Text = finalTotalAmount.ToString("N0");
        }


        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
        }

        private void txtDiscountAmount_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAdditionalCosts.Text.Trim()))
            {
                txtAdditionalCosts.Text = 0.ToString();
            }

            if (string.IsNullOrEmpty(txtDiscountAmount.Text.Trim()))
            {
                txtDiscountAmount.Text = 0.ToString();
            }
            RefreshFinalTotalAmount();
        }

        private void dgvInvoiceItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvInvoiceItems.SetEnumFormatting(e);
        }

        private void dgvInvoiceItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvInvoiceItems.Columns.Count != 5)
                throw new Exception();

            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.ItemId)].Visible = false;
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.UnitCostAverage)].Visible = false;

            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.ItemName)].HeaderText = Messages.ItemName;
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.Quantity)].HeaderText = Messages.Quantity;
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.UnitCost)].HeaderText = Messages.UnitCost;
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.UnitCostAverage)].HeaderText = Messages.UnitCostAverage;

            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.UnitCost)].Width = 110;
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.ItemName)].Width = 130;
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.Quantity)].Width = 110;
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.UnitCostAverage)].Width = 110;

            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.ItemName)].DisplayIndex = 0;  
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.UnitCost)].DisplayIndex = 1;
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.Quantity)].DisplayIndex = 2;
            dgvInvoiceItems.Columns[nameof(SelectedItemRequest.UnitCostAverage)].DisplayIndex = 3;

            dgvInvoiceItems.SetDecimalFormat(
                nameof(SelectedItemRequest.UnitCost),
                nameof(SelectedItemRequest.Quantity)); 
        }
    }
}
