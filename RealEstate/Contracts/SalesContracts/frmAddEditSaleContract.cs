using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using Microsoft.IdentityModel.Tokens;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using DataAccessLayer.DTOs;
using RealEstate.Global.Helpers;
using RealEstate.People.Controls;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Contracts
{
    public partial class frmAddEditSaleContract : frmBase
    {
        private enum enTabIndex
        {
            Person = 0, Contract = 1
        } 
        private enFormMode _mode;
        private long _saleContractId;
        private long _personId;
        public frmAddEditSaleContract()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
        }

        public frmAddEditSaleContract(long saleContractId, long personId)
        {
            InitializeComponent();
            _saleContractId = saleContractId;
            _mode = enFormMode.Edit;
            _personId = personId;
        }

        private async void frmAddEditSaleContract_Load(object sender, EventArgs e)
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

        private void ctrlSearchPerson1_OnPersonFound(object sender, ctrlSearchPerson.PersonFoundEventArgs e)
        {
            btnNext.Enabled = true;
            tpContract.Enabled = true;
            this.AcceptButton = btnNext;
            _personId = e.PersonId;
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            tcContract.SelectedIndex = (int)enTabIndex.Contract;
            btnSave.Enabled = true;
            this.AcceptButton = btnSave;
        }

        private async Task SetDefaultContractValues()
        {
            nudInstallmentIntervalMonths.Minimum = 1;
            nudInstallmentIntervalMonths.Value = 1;
            dtpFirstDueDate.Value = DateTime.UtcNow.AddMonths(1);
            dtpContractDate.Value = DateTime.UtcNow;
            dtpExpectedHandoverDate.Value = DateTime.UtcNow.AddMonths(1);
            dtpExpectedHandoverDate.Visible = false;
            txtAreaAtContract.Clear();
            txtDownPaymentAmount.Clear();
            txtContractAmount.Clear();
            rbInstallments.Checked = true;
            btnSave.Enabled = false;
            txtNotes.Visible = true;
            tpContract.Enabled = _mode == enFormMode.Edit;
            txtAreaAtContract.Clear();
            lblId.Text = Messages.NotAvailable;
            SetTitle();
            var building = await _buildingService.GetBuildingsLookUpAsync();
            cbBuildings.FillLookUpItems(building);
        }

        private void SetTitle()
        {
            lblTitle.Text = _mode == enFormMode.Add ? Messages.AddSaleContract : Messages.EditSaleContract;
        }


        private async Task LoadContractDataAsync()
        {
            var contract = await _saleContractService.GetContractByIdAsync(_saleContractId);
            if (contract == null)
            {
                MessageBox.Show(
                    Messages.SaleContractNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }
            lblId.Text = _saleContractId.ToString("N0");
            btnSave.Enabled = true;
            ctrlSearchPerson1.SearchText = _personId.ToString("N0");
            btnNext.Enabled = true;
            tcContract.Enabled = true;
            bool isCash = contract.InstallmentCount == null;
            dtpExpectedHandoverDate.Visible = true;
            rbCash.Checked = isCash;
            txtAreaAtContract.Text = contract.AreaAtContract.ToString("N0");
            txtContractAmount.Text = contract.ContractPrice.ToString("N0");
            txtDownPaymentAmount.Text = contract.DownPayment.ToString("N0");
            _isLoading = false;// temporary enable event (selected)
            cbBuildings.SelectedValue = contract.BuildingId;//Must be set before apartments set    
            _isLoading = true;
            cbApartments.SelectedValue = contract.ApartmentId;
            dtpContractDate.Value = contract.ContractDate.ToDateTime(TimeOnly.MinValue);
            txtNotes.Text = contract?.Notes;
            pnlCashContractData.Enabled = false;
            ctrlSearchPerson1.SearchEnabled = false;
            pnlCashContractData.Enabled = false;
            pnlAddInstallmentsData.Enabled = false;
            if (!isCash)
            {
                nudInstallmentIntervalMonths.Value = contract.InstallmentCount.Value;
                dtpExpectedHandoverDate.Value = contract.ExpectedHandoverDate.Value.ToDateTime(TimeOnly.MinValue);
                dtpFirstDueDate.Value = contract.FirstDueDate.Value.ToDateTime(TimeOnly.MinValue);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            if (_mode == enFormMode.Add)
            {
                var addRequest = new AddSaleContractRequest
                {
                    UserId = Session.User.UserId,
                    ApartmentId = cbApartments.MapLookUpValue().Value,
                    BuildingId = cbBuildings.MapLookUpValue().Value,
                    AreaAtContract = Convert.ToInt64(txtAreaAtContract.Text.Trim()),
                    ContractDate = DateOnly.FromDateTime(Convert.ToDateTime(dtpContractDate.Value)),
                    ContractPrice = Convert.ToInt64(txtContractAmount.Text.Trim()),
                    DownPayment = Convert.ToInt64(txtDownPaymentAmount.Text.Trim()),
                    Notes = txtNotes.Text.Trim(),

                    PersonId = _personId,

                    FirstDueDate = rbInstallments.Checked ? DateOnly.FromDateTime(dtpFirstDueDate.Value) : null,
                    InstallmentCount = rbInstallments.Checked ? (int)nudInstallmentIntervalMonths.Value : null
                };
                var addResponse = await _saleContractService.AddAsync(addRequest);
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
                _saleContractId = addResponse.Id;
                _mode = enFormMode.Edit;
                frmAddEditSaleContract_Load(sender, e);
                return;
            }

            var editRequest = new UpdateSaleContractRequest
            {
                SaleContractId = _saleContractId,
                UserId = Session.User.UserId,
                Notes = txtNotes.Text.Trim(),
                ExpectedHandoverDate = DateOnly.FromDateTime(dtpExpectedHandoverDate.Value)
            };
            var editResponse = await _saleContractService.UpdateAsync(editRequest);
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
            frmAddEditSaleContract_Load(sender, e);
            return;
        }

        private void dtpFirstDueDate_ValueChanged(object sender, EventArgs e)
        {
            if (_mode == enFormMode.Edit)
                return;

            dtpExpectedHandoverDate.Value = dtpFirstDueDate.Value.AddMonths((int)nudInstallmentIntervalMonths.Value);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void NumericValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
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

        private void txtAreaAtContract_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAreaAtContract.Text) || !long.TryParse(txtAreaAtContract.Text,
           NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out long downPayment) || downPayment <= 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAreaAtContract, Messages.InvalidArea);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAreaAtContract, string.Empty);
            }
        }

        private void txtDownPaymentAmount_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtDownPaymentAmount.Text) || !long.TryParse(txtDownPaymentAmount.Text,
             NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out long downPayment) || downPayment <= 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDownPaymentAmount, Messages.DownPaymentMustBePositive);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtDownPaymentAmount, string.Empty);
            }

            if (!long.TryParse(txtContractAmount.Text, NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture, out long amount) || amount <= downPayment)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDownPaymentAmount, Messages.DownPaymentMustBeLessThenContractAmount);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtDownPaymentAmount, string.Empty);
            }
        }

        private void txtContractAmount_Validating(object sender, CancelEventArgs e)
        {
            if (!long.TryParse(txtContractAmount.Text, NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture, out long amount) || amount <= 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtContractAmount, Messages.AmountMustBePositive);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtContractAmount, string.Empty);
            }
        }

        private void rbInstallments_CheckedChanged(object sender, EventArgs e)
        {
            gbInstallments.Enabled = true;
        }

        private void rbCash_CheckedChanged(object sender, EventArgs e)
        {
            gbInstallments.Enabled = false;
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
    }
}
