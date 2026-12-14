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

        public frmAddEditRentalContract(long rentalcContractId, long personId)
        {
            InitializeComponent();
            _rentalContractId = rentalcContractId;
            _personId = personId;
            _mode = enFormMode.Edit;
        }

        private async void frmAddEditRentalContract_Load(object sender, EventArgs e)
        {
            this.AcceptButton = ctrlSearchPerson1.SearchButton;
            await SetDefaultContractValues();
            if (_mode == enFormMode.Edit)
            {
                ctrlSearchPerson1.LoadData(_personId);
                await LoadContractDataAsync();
            }
        }

        private async Task SetDefaultContractValues()
        {
            btnNext.Enabled = false;
            btnSave.Enabled = false;
            tpContract.Enabled = false;
            nudMonthsCount.Minimum = 1;
            nudMonthsCount.Value = 1;
            txtContractNotes.Clear();
            txtRentAmount.Clear();
            txtSecurityDeposit.Clear();
            dtpContractDate.Value = DateTime.UtcNow;
            lblEndDate.Text = DateTime.UtcNow.AddMonths(12).ToString();
            lblContractId.Text = Messages.NotAvailable;
            SetTitle();
            FillBuildingsInCombobox(cbBuildings, false);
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
            tpContract.Enabled = true;
            btnSave.Enabled = true;
            ctrlSearchPerson1.SearchText = _personId.ToString("N0");
            txtRentAmount.Text = contract.RentAmount.ToString("N0");
            txtSecurityDeposit.Text = contract.SecurityDepositAgreed.ToString("N0"); 
            dtpStartDate.Value = contract.StartDate.ToDateTime(TimeOnly.MinValue);
            dtpContractDate.Value = contract.ContractDate.ToDateTime(TimeOnly.MinValue);
            dtpFirstDueDate.Value = contract.FirstDueDate.ToDateTime(TimeOnly.MinValue);
            nudMonthsCount.Value = contract.DurationMonths;
            btnNext.Enabled = true;
            tcContract.Enabled = true;
            lblContractId.Text = _rentalContractId.ToString("N0");
            lblEndDate.Text = contract.EndDate.ToString();
            _isLoading = false;// temporary enable event (selected)
            cbBuildings.SelectedValue = contract.BuildingId;//Must be set before apartments set    
            _isLoading = true;
            cbApartments.SelectedValue = contract.ApartmentId;
            txtContractNotes.Text = contract?.Notes;
            pnlNonEditableData.Enabled = false;
            ctrlSearchPerson1.SearchEnabled = false;
            pnlEditableData.Enabled = contract.IsDelivered;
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
            btnSave.Enabled = true;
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
                    RentAmount = Convert.ToInt64(txtRentAmount.Text.Trim()),
                    SecurityDepositAgreed = Convert.ToInt64(txtSecurityDeposit.Text.Trim()),
                    ContractDate = DateOnly.FromDateTime(dtpContractDate.Value),
                    DurationMonths = Convert.ToInt32(nudMonthsCount.Value),
                    FirstDueDate = DateOnly.FromDateTime(dtpFirstDueDate.Value),
                    StartDate = DateOnly.FromDateTime(dtpStartDate.Value),
                    PersonId = _personId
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
                FirstDueDate = DateOnly.FromDateTime(dtpFirstDueDate.Value),
                StartDate = DateOnly.FromDateTime(dtpStartDate.Value),
                ContractDate = DateOnly.FromDateTime(dtpContractDate.Value),
                RentalContractId = _rentalContractId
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
            apartments = _mode == enFormMode.Add ? await _apartmentService.GetAvailableApartmentsLookUpItemsAsync(cbBuildings.MapLookUpValue().Value) :
                await _apartmentService.GetBuildingApartmentsLookUpItemsAsync(cbBuildings.MapLookUpValue().Value);
            cbApartments.FillLookUpItems(apartments);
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
              NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out long deposit) || deposit <= 0)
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

        private void btnNext_Click(object sender, EventArgs e)
        {
            tcContract.SelectedIndex = (int)enTabIndex.Contract;
            this.AcceptButton = btnSave;
        }

        private void dtpFirstDueDate_Validating(object sender, CancelEventArgs e)
        {
            if (DateOnly.FromDateTime(dtpFirstDueDate.Value.Date) < DateOnly.FromDateTime( dtpStartDate.Value.Date))
            {
                e.Cancel = true;
                errorProvider1.SetError(dtpFirstDueDate, Messages.FirstDueDateCannotBeLessThanStartDate);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(dtpFirstDueDate, string.Empty);
            }
        }

        private void dtpStartDate_Validating(object sender, CancelEventArgs e)
        {
            if (DateOnly.FromDateTime(dtpStartDate.Value.Date) < DateOnly.FromDateTime(dtpContractDate.Value))
            {
                e.Cancel = true;
                errorProvider1.SetError(dtpStartDate, Messages.StartDateCannotBeLessThanContractDate); 
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(dtpStartDate, string.Empty);
            }
        }
    }
}
