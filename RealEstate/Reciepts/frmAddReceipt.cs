using BusinessLayer.Helpers;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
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
using System.Windows.Forms;

namespace RealEstate.Reciepts
{
    public partial class frmAddReceipt : frmBase
    {
        private long _personId;
        GetAllocationTypeResponse _allocation;
        private enum enMode { Fast = 1, Slow = 2 }
        private enMode _mode;
        private long _buildingId;
        private long _apartmentId;

        public class DepositSettlementEventArgs : EventArgs
        {
            public decimal Amount { get; set; }
            public long ReceiptAllocationId { get; set; }
        }
        public event EventHandler<DepositSettlementEventArgs> OnDepositSettled;
        private enum enTabIndex
        {
            Person = 0, Receipt = 1
        }

        public frmAddReceipt()
        {
            InitializeComponent();
            _mode = enMode.Slow;
        }

        public frmAddReceipt(long buildingId, long apartmentId, long personId)
        {
            InitializeComponent();
            _mode = enMode.Fast;
            _apartmentId = apartmentId;
            _personId = personId;
            _buildingId = buildingId;
        }

        private void frmAddReceipt_Load(object sender, EventArgs e)
        {
            btnNext.Enabled = false;
            btnSave.Enabled = false;
            tpReceipt.Enabled = false;
            SetDefaultContractValues();
            if (_mode == enMode.Fast)
            {
                ctrlSearchPerson1.SearchText = _personId.ToString();
                ctrlSearchPerson1.SearchButton.PerformClick();
                btnNext.PerformClick();
                cbBuildings.SelectedValue = _buildingId;
                cbApartments.SelectedValue = _apartmentId;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            decimal amount = Convert.ToDecimal(txtReceiptAmount.Text.Trim());
            var addRequest = new AddReceiptAllocationRequest
            {
                UserId = Session.User.UserId,
                ApartmentId = cbApartments.MapLookUpValue().Value,
                PersonId = _personId,
                AllocationType = _allocation.AllocationType,
                Amount = amount,
                Notes = txtNotes.Text.Trim(),
                ReceiptDate = DateOnly.FromDateTime(dtpReceiptDate.Value)
            };
            var addResponse = _receiptAllocationService.Add(addRequest);
            if (!addResponse.IsSuccess)
            {
                MessageBox.Show(addResponse.Message,
                Messages.FailCaption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                return;
            }

            if (_allocation.AllocationType == enReceiptAllocationType.RentalDepositSettlement)
            {
                OnDepositSettled?.Invoke(this, new DepositSettlementEventArgs 
                {
                    Amount = amount,
                    ReceiptAllocationId= addResponse.Id 
                });
            }

            MessageBox.Show(addResponse.Message,
            Messages.SuccessCaption,
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
            lblReceiptId.Text = addResponse.Id.ToString("N0");
            lblReceiptNumber.Text = addResponse.ReceiptNumber;
            btnSave.Enabled = false;
            tcContract.Enabled = false;
            return;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SetDefaultContractValues()
        {
            btnSave.Enabled = false;
            dtpReceiptDate.Value = DateTime.UtcNow;
            txtReceiptAmount.Clear();
            lblRemainingAmount.Text = Messages.NotAvailable;
            lblReceiptId.Text = Messages.NotAvailable;
            lblReceiptAllocationType.Text = Messages.NotAvailable;
            lblReceiptNumber.Text = Messages.NotAvailable;
            FillBuildingsInCombobox(cbBuildings, false);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tcContract.SelectedIndex = (int)enTabIndex.Receipt;
            this.AcceptButton = btnSave;
        }

        private void ctrlSearchPerson1_OnPersonFound(object sender, People.Controls.ctrlSearchPerson.PersonFoundEventArgs e)
        {
            btnNext.Enabled = true;
            tpReceipt.Enabled = true;
            this.AcceptButton = btnNext;
            _personId = e.PersonId;
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            //must set dueDate to past for debugging
            long? builidingId = cbBuildings.MapLookUpValue();
            if (builidingId == null)
                return;

            var apartments = _apartmentService.GetBlockedApartmentsLookUpItems(builidingId.Value, _personId);
            cbApartments.FillLookUpItems(apartments);
        }

        private void cbApartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            long? apartmentId = cbApartments.MapLookUpValue();
            if (apartmentId == null)
                return;

            var allocation = _apartmentService.GetAllocationType(apartmentId.Value);
            if (allocation == null)
            {
                MessageBox.Show(
                    Messages.NotFoundCaption,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            btnSave.Enabled = true;
            _allocation = allocation;
            lblTitle.Text = _allocation.AllocationType == enReceiptAllocationType.RentalDepositSettlement ?
                Messages.AddDepositSettlementReceipt : Messages.AddReceipt;
            lblReceiptAllocationType.Text = allocation.AllocationType.GetDisplayName();
            lblRemainingAmount.Text = allocation.RemainingAmount.ToString("N0");
        }

        private void cbApartments_Validating(object sender, CancelEventArgs e)
        {
            if (cbApartments.SelectedValue == null)
            {
                e.Cancel = true;
                errorProvider1.SetError(cbApartments, Messages.ApartmentMustBeSelected);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(cbApartments, string.Empty);
            }
        }

        private void txtReceiptAmount_Validating(object sender, CancelEventArgs e)
        {
            string amountText = txtReceiptAmount.Text.Trim();
            decimal amount;
            bool validAmount = decimal.TryParse(amountText, out amount);
            if (!validAmount || string.IsNullOrEmpty(amountText) || amount <= 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtReceiptAmount, Messages.AmountMustBePositive);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtReceiptAmount, string.Empty);
            }

            if (_allocation != null && amount > _allocation.RemainingAmount)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtReceiptAmount, Messages.AmountCanNotExceedRemaining);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtReceiptAmount, string.Empty);
            }
        }

        private void txtReceiptAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = char.IsDigit(e.KeyChar);
        }
    }
}
