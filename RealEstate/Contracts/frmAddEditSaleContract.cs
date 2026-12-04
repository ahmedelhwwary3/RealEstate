using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using Microsoft.IdentityModel.Tokens;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.People.Controls;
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

        public frmAddEditSaleContract(long saleContractId)
        {
            InitializeComponent();
            _saleContractId = saleContractId;
            _mode = enFormMode.Edit;
        }

        private void frmAddEditSaleContract_Load(object sender, EventArgs e)
        {
            btnNext.Enabled = false;
            btnSave.Enabled = false;
        }

        private void ctrlSearchPerson1_OnPersonFound(object sender, ctrlSearchPerson.PersonFoundEventArgs e)
        {
            btnNext.Enabled = true;
            _personId = e.PersonId;
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            tcContract.SelectedIndex = (int)enTabIndex.Contract;
            await SetDefaultContractValues();
            if (_mode == enFormMode.Edit)
            {
                await LoadContractDataAsync();
            }
        }

        private async Task SetDefaultContractValues()
        {
            var building = await _buildingService.GetBuildingsLookUpAsync();
            cbBuildings.FillLookUpItems(building);
            nudInstallmentIntervalMonths.Minimum = 1;
            nudInstallmentIntervalMonths.Value = 1;
            dtpFirstDueDate.Value = DateTime.UtcNow;
            dtpExpectedHandoverDate.Text = DateTime.UtcNow.AddMonths(1).ToString();
            dtpExpectedHandoverDate.Enabled = false;
            txtAreaAtContract.Clear();
            txtDownPaymentAmount.Clear();
            txtContractAmount.Clear();
            rbInstallments.Checked = true;
            btnSave.Enabled = true;
            lblNotesValue.Visible = false;
            lblNotesTitle.Visible = true;
            txtNotes.Visible = true;
            txtAreaAtContract.Clear();
            SetTitle();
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
            bool isCash = contract.InstallmentCount == null;
            pnlCashContractData.Enabled = false;
            pnlAddInstallmentsData.Enabled = false;
            dtpExpectedHandoverDate.Enabled = true;
            rbCash.Checked = isCash;
            txtAreaAtContract.Text = contract.AreaAtContract.ToString("N0");
            txtContractAmount.Text = contract.ContractPrice.ToString("N0");
            txtDownPaymentAmount.Text = contract.DownPayment.ToString("N0");
            cbBuildings.SelectedValue = contract.BuildingId;//Must be set before apartments set
            cbApartments.SelectedValue = contract.ApartmentId;
            lblNotesValue.Visible = true;
            lblNotesTitle.Visible = false;
            txtNotes.Visible = false;
            txtNotes.Text = contract?.Notes;
            if (!isCash)
            {
                nudInstallmentIntervalMonths.Value = contract.InstallmentCount.Value;
                dtpFirstDueDate.Value = Convert.ToDateTime(contract.FirstDueDate);
                dtpExpectedHandoverDate.Value = Convert.ToDateTime(contract.ExpectedHandoverDate);
            }
        }

        private void txtTotalAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
        }

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            var apartments = await _apartmentService.GetBuildingApartmentsLookUpItemsAsync(cbBuildings.MapLookUpValue().Value);
            cbApartments.FillLookUpItems(apartments);
        }

        private void rbCash_CheckedChanged(object sender, EventArgs e)
        {
            gbInstallments.Enabled = false;
        }

        private void rbInstallments_CheckedChanged(object sender, EventArgs e)
        {
            gbInstallments.Enabled = true;
        }

        private void txtContractAmount_Validating(object sender, CancelEventArgs e)
        {
            if (Convert.ToInt64(txtContractAmount.Text) > 0 && !string.IsNullOrEmpty(txtContractAmount.Text))
            {
                e.Cancel = false;
                errorProvider1.SetError(txtContractAmount, string.Empty);
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txtContractAmount, Messages.AmountMustBePositive);
            }
        }

        private void txtDownPaymentAmount_Validating(object sender, CancelEventArgs e)
        {

            if (Convert.ToInt64(txtDownPaymentAmount.Text) > 0 && !string.IsNullOrEmpty(txtDownPaymentAmount.Text))
            {
                e.Cancel = false;
                errorProvider1.SetError(txtDownPaymentAmount, string.Empty);
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDownPaymentAmount, Messages.AmountMustBePositive);
            }
        }

        private void txtAreaAtContract_Validating(object sender, CancelEventArgs e)
        {
            if (Convert.ToInt64(txtDownPaymentAmount.Text) > 0 && !string.IsNullOrEmpty(txtAreaAtContract.Text))
            {
                e.Cancel = false;
                errorProvider1.SetError(txtDownPaymentAmount, string.Empty);
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDownPaymentAmount, Messages.AmountMustBePositive);
            }
        }

        private void txtContractAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
        }

        private void txtDownPaymentAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
        }

        private void txtAreaAtContract_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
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
                    ContractDate = DateOnly.FromDateTime(Convert.ToDateTime(txtAreaAtContract.Text)),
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

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
