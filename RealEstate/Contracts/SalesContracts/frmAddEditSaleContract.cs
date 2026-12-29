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
using System.Windows.Forms;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using BusinessLayer.Helpers;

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
        private bool _isCash;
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

        private void frmAddEditSaleContract_Load(object sender, EventArgs e)
        {
            btnNext.Enabled = false;
            btnSave.Enabled = false;
            tpContract.Enabled = false;
            this.AcceptButton = ctrlSearchPerson1.SearchButton;
            SetDefaultContractValues();
            if (_mode == enFormMode.Edit)
            {
                ctrlSearchPerson1.LoadData(_personId);
                LoadContractData();
            }
        }

        private void ctrlSearchPerson1_OnPersonFound(object sender, ctrlSearchPerson.PersonFoundEventArgs e)
        {
            btnNext.Enabled = true;
            tpContract.Enabled = true;
            this.AcceptButton = btnNext;
            _personId = e.PersonId;
            btnSave.Enabled = true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tcContract.SelectedIndex = (int)enTabIndex.Contract;
            this.AcceptButton = btnSave;
        }

        private void SetDefaultContractValues()
        {
            nudInstallmentIntervalMonths.Minimum = 1;
            nudInstallmentIntervalMonths.Value = 1;
            dtpFirstDueDate.Value = DateTime.UtcNow.AddMonths(1);
            dtpContractDate.Value = DateTime.UtcNow;
            lblExpectedHandoverDate.Text = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(1)).ToString();
            txtAreaAtContract.Clear();
            txtDownPaymentAmount.Text = 0.ToString();
            txtContractAmount.Clear();
            txtAreaAtContract.Clear();
            btnSave.Enabled = false;
            txtNotes.Visible = true;
            tpContract.Enabled = _mode == enFormMode.Edit;
            lblId.Text = Messages.NotAvailable;
            lblExpectedHandoverDate.Text = Messages.NotAvailable;
            SetPaymentType();
            SetTitle();
            FillBuildingsInCombobox(cbBuildings, false);
        }

        private void SetTitle()
        {
            lblTitle.Text = _mode == enFormMode.Add ? Messages.AddSaleContract : Messages.EditSaleContract;
        }


        private void LoadContractData()
        {
            var contract = _saleContractService.GetContractById(_saleContractId);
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
            _isCash = contract.InstallmentCount == null && contract.DownPayment == 0;
            txtAreaAtContract.Text = contract.AreaAtContract.ToString("N0");
            txtContractAmount.Text = contract.ContractPrice.ToString("N0");
            txtDownPaymentAmount.Text = contract.DownPayment.ToString("N0"); // temporary enable event (selected)
            cbBuildings.SelectedValue = contract.BuildingId;//Must be set before apartments set     
            cbApartments.SelectedValue = contract.ApartmentId;
            dtpContractDate.Value = contract.ContractDate.ToDateTime(TimeOnly.MinValue);
            txtNotes.Text = contract?.Notes;
            pnlCashContractData.Enabled = false;
            ctrlSearchPerson1.SearchEnabled = false;
            pnlCashContractData.Enabled = false;
            pnlAddInstallmentsData.Enabled = false;
            if (!_isCash)
            {
                nudInstallmentIntervalMonths.Value = contract.InstallmentCount.Value;
                lblExpectedHandoverDate.Text = contract.ExpectedHandoverDate.Value.ToString();
                dtpFirstDueDate.Value = contract.FirstDueDate.Value.ToDateTime(TimeOnly.MinValue);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            if (_mode == enFormMode.Add)
            {
                var addRequest = new AddSaleContractRequest
                {
                    UserId = Session.User.UserId,
                    ApartmentId = cbApartments.MapLookUpValue().Value,
                    AreaAtContract = Convert.ToInt64(txtAreaAtContract.Text.Trim()),
                    ContractDate = DateOnly.FromDateTime(Convert.ToDateTime(dtpContractDate.Value)),
                    ContractPrice = Convert.ToInt64(txtContractAmount.Text.Trim()),
                    DownPayment = Convert.ToInt64(txtDownPaymentAmount.Text.Trim()),
                    Notes = txtNotes.Text.Trim(),

                    PersonId = _personId,

                    FirstDueDate = !_isCash ? DateOnly.FromDateTime(dtpFirstDueDate.Value) : null,
                    InstallmentCount = !_isCash ? (int)nudInstallmentIntervalMonths.Value : null
                };
                var addResponse = _saleContractService.Add(addRequest);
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
                FirstDueDate = DateOnly.FromDateTime(dtpFirstDueDate.Value),
                InstallmentIntervalMonths = (int)nudInstallmentIntervalMonths.Value
            };
            var editResponse = _saleContractService.Update(editRequest);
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
            UpdateExpectedHoverDate();
        }

        private void nudInstallmentIntervalMonths_ValueChanged(object sender, EventArgs e)
        {
            UpdateExpectedHoverDate();
        }

        private void UpdateExpectedHoverDate()
        {
            lblExpectedHandoverDate.Text = DateOnly.FromDateTime(dtpFirstDueDate.Value.AddMonths((int)nudInstallmentIntervalMonths.Value)).ToString();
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
            if (string.IsNullOrEmpty(txtAreaAtContract.Text) || !decimal.TryParse(txtAreaAtContract.Text,
           NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out decimal downPayment) || downPayment <= 0)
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
            if (string.IsNullOrEmpty(txtDownPaymentAmount.Text) || !decimal.TryParse(txtDownPaymentAmount.Text,
             NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out decimal downPayment) || downPayment < 0) // can be zero (cash)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDownPaymentAmount, Messages.DownPaymentCanNotBeNegative);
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
            if (!decimal.TryParse(txtContractAmount.Text, NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture, out decimal amount) || amount <= 0)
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

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbBuildings.SelectedValue == null ||
                 cbBuildings.SelectedValue == DBNull.Value)
                return;

            var apartments = new List<LookupDTO>();
            apartments = _mode == enFormMode.Add ? _apartmentService.GetAvailableApartmentsLookUpItems(cbBuildings.MapLookUpValue().Value) :
                _apartmentService.GetBuildingApartmentsLookUpItems(cbBuildings.MapLookUpValue().Value);
            cbApartments.FillLookUpItems(apartments);
        }

        private void txtDownPaymentAmount_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDownPaymentAmount.Text))
                return;

            SetPaymentType();
        }

        private void SetPaymentType()
        {
            decimal amount = Convert.ToDecimal(txtDownPaymentAmount.Text.Trim());
            _isCash = amount == 0;
            pnlAddInstallmentsData.Enabled = !_isCash;
            enSalePaymentType type = _isCash ? enSalePaymentType.Cash : enSalePaymentType.InstallmentsWithDownpayment;
            lblContractPaymentType.Text = type.GetDisplayName();
        }

        private void cbApartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            long? apartmentId = cbApartments.MapLookUpValue();
            if (apartmentId == null)
                return;

            decimal? area = _apartmentService.GetArea(apartmentId.Value);
            if (area == null)
            {
                MessageBox.Show(Messages.ApartmentAreaNotFound,
                    Messages.FailCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            txtAreaAtContract.Text = area?.ToString("N0");
        }
    }
}
