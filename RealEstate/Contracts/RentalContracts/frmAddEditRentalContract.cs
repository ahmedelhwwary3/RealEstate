using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Contracts
{
    public partial class frmAddEditRentalContract : frmBase
    {
        private enum enTabIndex
        {
            Person = 0, Contract = 1
        }
        private enFormMode _mode;
        private long _rentalContractId;
        private long _personId;
        public frmAddEditRentalContract()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
        }

        public frmAddEditRentalContract(long rentalcContractId)
        {
            InitializeComponent();
            _rentalContractId = rentalcContractId;
            _mode = enFormMode.Edit;
        }

        private async void frmAddEditRentalContract_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            btnNext.Enabled = false;
            btnSave.Enabled = false;
            tpContract.Enabled = false;
            await SetDefaultContractValues();
            if (_mode == enFormMode.Edit)
            {
                await ctrlSearchPerson1.LoadData(_personId);
                await LoadContractDataAsync();
            }
            _isLoading = false;
        }

        private async Task SetDefaultContractValues()
        {
            _isLoading = true;
            nudMonthsCount.Minimum = 1;
            nudMonthsCount.Value = 1;
            txtContractNotes.Clear();
            txtRentAmount.Clear();
            txtSecurityDeposit.Clear();
            dtpActualTerminationDate.Value = DateTime.UtcNow;
            dtpDeliveryDate.Value = DateTime.UtcNow;
            dtpReturnDate.Value = DateTime.UtcNow;
            dtpContractDate.Value = DateTime.UtcNow;
            dtpDeliveryDate.Value = DateTime.UtcNow;
            dtpReturnDate.Value = DateTime.UtcNow;
            lblEndDate.Text = DateTime.UtcNow.AddMonths(12).ToString();
            lblContractId.Text = Messages.NotAvailable;
            pnlNonEditableData.Enabled = false;
            lblActualTerminationDate.Visible = false;
            lblDeliveryDate.Visible = false;
            lblReturnDate.Visible = false;
            chkActions.Checked = false;
            SetTitle();
            await FillBuildingsInCombobox(cbBuildings);
            await FillAvailableApartmentsInCombobox();
            _isLoading = false;
        }

        private async Task FillAvailableApartmentsInCombobox()
        {
            _isLoading = true;
            var apartments = await _apartmentService.GetAvailableBuildingApartmentsLookUpItemsAsync(cbBuildings.MapLookUpValue().Value);
            cbApartments.FillLookUpItems(apartments);
            _isLoading = true;
        }

        private async Task LoadContractDataAsync()
        {
            var contract = await _rentalContractService.GetContractByIdAsync(_rentalContractId);
            if (contract == null)
            {
                MessageBox.Show(
                    Messages.RentalContractNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }
            btnSave.Enabled = true;
            ctrlSearchPerson1.SearchText = _personId.ToString("N0");
            txtRentAmount.Text = contract.RentAmount.ToString("N0");
            txtSecurityDeposit.Text = contract.SecurityDepositAgreed.ToString("N0");
            dtpStartDate.Value = contract.StartDate.ToDateTime(TimeOnly.MinValue);
            nudMonthsCount.Value = contract.DurationMonths;
            btnNext.Enabled = true;
            tcContract.Enabled = true;
            lblContractId.Text = _rentalContractId.ToString("N0");
            lblEndDate.Text = contract.EndDate.ToString();
            _isLoading = false;// temporary enable event (selected)
            cbBuildings.SelectedValue = contract.BuildingId;//Must be set before apartments set    
            _isLoading = true;
            cbApartments.SelectedValue = contract.ApartmentId;
            dtpContractDate.Value = contract.ContractDate.ToDateTime(TimeOnly.MinValue);
            txtContractNotes.Text = contract?.Notes;
            pnlCashContractData.Enabled = false;
            ctrlSearchPerson1.SearchEnabled = false;
            pnlCashContractData.Enabled = false;
            HandleRadioButtons(contract);
        }

        private void HandleRadioButtons(GetRentalContractByIdResponse? contract = null)
        {
            if (contract == null)
            {
                gbActions.Enabled = true;
                rbDeliver.Enabled = true;
                rbDepositSettlement.Enabled = false;
                rbReturn.Enabled = false;
                rbTerminate.Enabled = false;

                dtpDeliveryDate.Enabled = false;
                dtpDepositSettlement.Enabled = false;
                dtpReturnDate.Enabled = false;
                dtpActualTerminationDate.Enabled = false;
                return;
            }
            bool stillWithCustomer = contract.ReturnDate == null && contract.ActualTerminationDate == null;
            gbActions.Enabled = !stillWithCustomer && contract.DepositSettlementDate != null;//Only allow deposit settlement after delivering or termenate
            rbTerminate.Enabled = stillWithCustomer;
            rbReturn.Enabled = stillWithCustomer;
            rbDeliver.Enabled = contract.DeliveryDate == null && !stillWithCustomer;
            rbDepositSettlement.Enabled = contract.DepositSettlementDate == null && !stillWithCustomer;

            if (contract.DeliveryDate != null)
            {
                lblDeliveryDate.Visible = true;
                lblDeliveryDate.Text = contract.DeliveryDate.ToString();
                dtpDeliveryDate.Visible = false;
            }
            if (contract.DepositSettlementDate != null)
            {
                lblDepositSettlement.Visible = true;
                lblDepositSettlement.Text = contract.DeliveryDate.ToString();
                dtpDepositSettlement.Visible = false;
            }
            if (contract.ActualTerminationDate != null)
            {
                lblActualTerminationDate.Visible = true;
                lblActualTerminationDate.Text = contract.DeliveryDate.ToString();
                dtpActualTerminationDate.Visible = false;
            }
            if (contract.ReturnDate != null)
            {
                lblReturnDate.Visible = true;
                lblReturnDate.Text = contract.DeliveryDate.ToString();
                dtpReturnDate.Visible = false;
            }
        }


        private void SetTitle()
        {
            lblTitle.Text = _mode == enFormMode.Add ? Messages.AddRentalContract : Messages.EditRentalContract;
        }


        private void ctrlSearchPerson1_OnPersonFound(object sender, RealEstate.People.Controls.ctrlSearchPerson.PersonFoundEventArgs e)
        {
            btnNext.Enabled = true;
            tpContract.Enabled = true;
            this.AcceptButton = btnNext;
            _personId = e.PersonId;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            if (_mode == enFormMode.Add)
            {
                var addRequest = new AddRentalContractRequest 
                {
                    UserId = Session.User.UserId, 
                    Notes = txtContractNotes.Text.Trim(),
                    ApartmentId = cbApartments.MapLookUpValue().Value, 
                    RentAmount=Convert.ToInt64(txtRentAmount.Text.Trim()),
                    SecurityDepositAgreed=Convert.ToInt64(txtSecurityDeposit.Text.Trim()),
                    ContractDate=DateOnly.FromDateTime(dtpContractDate.Value),
                    DeliveryDate= DateOnly.FromDateTime(dtpDeliveryDate.Value),
                    DurationMonths=Convert.ToInt32(nudMonthsCount.Value),
                    FirstDueDate = DateOnly.FromDateTime(dtpFirstDueDate.Value),
                    StartDate = DateOnly.FromDateTime(dtpStartDate.Value),
                };
                var addResponse = await _rentalContractService.AddAsync(addRequest);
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
                _rentalContractId = addResponse.Id;
                _mode = enFormMode.Edit;
                frmAddEditRentalContract_Load(sender, e);
                return;
            }

            var editRequest = new UpdateRentalContractRequest
            {
                UserId = Session.User.UserId,
                Notes = txtContractNotes.Text.Trim(),  
                DeliveryDate = DateOnly.FromDateTime(dtpDeliveryDate.Value), 
                FirstDueDate=DateOnly.FromDateTime(dtpFirstDueDate.Value),
                StartDate = DateOnly.FromDateTime(dtpStartDate.Value),
                ActualTerminationDate=DateOnly.FromDateTime(dtpActualTerminationDate.Value),
                DepositSettlementDate= DateOnly.FromDateTime(dtpDepositSettlement.Value),
                ReturnDate = DateOnly.FromDateTime(dtpReturnDate.Value),
                DepositRefundedAmount= Convert.ToInt64(txtDepositRefundedAmount.Text.Trim()),
                RentalContractId =_rentalContractId 
            };
            var editResponse = await _rentalContractService.UpdateAsync(editRequest);
            if (!editResponse.IsSuccess)
            {
                MessageBox.Show(editResponse.Message,
            Messages.FailCaption,
              MessageBoxButtons.OK,
              MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(editResponse.Message,
              Messages.SuccessCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            frmAddEditRentalContract_Load(sender, e);
            return;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            var apartments = new List<LookupDTO>();
            apartments = _mode == enFormMode.Add ? await _apartmentService.GetAvailableBuildingApartmentsLookUpItemsAsync(cbBuildings.MapLookUpValue().Value) :
                await _apartmentService.GetBuildingApartmentsLookUpItemsAsync(cbBuildings.MapLookUpValue().Value);
            cbApartments.FillLookUpItems(apartments);
        }

        private void chkActions_CheckedChanged(object sender, EventArgs e)
        {
            gbActions.Enabled = chkActions.Checked;
        }

        private void cbApartments_Validating(object sender, CancelEventArgs e)
        {
            if (cbApartments.Items.Count == 0 || cbApartments.SelectedItem == null)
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

        private void txtRentAmount_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtRentAmount.Text) || !long.TryParse(txtRentAmount.Text,
              NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out long rentAmount) || rentAmount <= 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtRentAmount, Messages.InvalidArea);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtRentAmount, string.Empty);
            }
        }

        private void txtSecurityDeposit_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSecurityDeposit.Text) || !long.TryParse(txtSecurityDeposit.Text,
              NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out long deposit)|| deposit<=0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSecurityDeposit, Messages.InvalidArea);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtSecurityDeposit, string.Empty);
            }
        }
    }
}
