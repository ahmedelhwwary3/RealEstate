using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;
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
using static RealEstate.Reciepts.frmAddReceipt;

namespace RealEstate.SupplierPayments
{
    public partial class frmAddSupplierPayment : frmBase
    {
        private enum enTabIndex
        {
            Person = 0, Payment = 1
        }
        public enum enMode { Person = 1,  Invoice = 2 }
        public enMode? _mode;
        private long _personId;
        private (long purchaseInvoiceId, decimal? remainingAmount) _invoiceDetails;
        public frmAddSupplierPayment()
        {
            InitializeComponent();
            _mode = null;
        }

        public frmAddSupplierPayment(long personOrInvoiceId, enMode mode)
        {
            InitializeComponent();
            if (mode == enMode.Person)
            { 
                _personId = personOrInvoiceId;
                _mode = enMode.Person;
            }
            else
            {
                var personId = _purchaseInvoiceService.GetPersonId(personOrInvoiceId);
                if (personId == null)
                {
                    _mode = null;
                    return;
                }
                _personId = personId.Value;
                _invoiceDetails.purchaseInvoiceId = personOrInvoiceId;
                _invoiceDetails.remainingAmount = _purchaseInvoiceService.GetRemainingAmount(personOrInvoiceId);
                _mode = enMode.Invoice;
            }
        }
         

        private void ctrlSearchPerson1_OnPersonFound(object sender, RealEstate.People.Controls.ctrlSearchPerson.PersonFoundEventArgs e)
        {
            btnNext.Enabled = true;
            tpPayment.Enabled = true;
            this.AcceptButton = btnNext;
            _personId = e.PersonId;
            FillInvoicesInCombobox();
        }

        private void frmAddSupplierPayment_Load(object sender, EventArgs e)
        {
            btnNext.Enabled = false;
            btnSave.Enabled = false;
            tpPayment.Enabled = false;
            SetDefaultContractValues();
            if (_mode == enMode.Person || _mode == enMode.Invoice)
            {
                ctrlSearchPerson1.SearchText = _personId.ToString();
                ctrlSearchPerson1.SearchButton.PerformClick();
                btnNext.PerformClick();
            }

            if (_mode == enMode.Invoice)
            {
                cbInvoices.SelectedValue = _invoiceDetails.purchaseInvoiceId;
                lblRemainingAmount.Text = _invoiceDetails.remainingAmount?.ToString("N0");
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tcContract.SelectedIndex = (int)enTabIndex.Payment;
            this.AcceptButton = btnSave;
        }

        private void SetDefaultContractValues()
        {
            btnSave.Enabled = false;
            dtpPaymentDate.Value = DateTime.UtcNow;
            txtPaymentAmount.Clear();
            lblRemainingAmount.Text = Messages.NotAvailable;
            lblPaymentId.Text = Messages.NotAvailable;
        }

        private void FillInvoicesInCombobox()
        {
            var invoices = _purchaseInvoiceService.GetUnpaidCompletedInvoicesLookUp(_personId);
            if (invoices.Count == 0)
            {
                MessageBox.Show(
                    Messages.PurchaseInvoicesNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                cbInvoices.Enabled = false;
                return;
            }
            cbInvoices.FillLookUpItems(invoices, null);
            cbInvoices.SelectedIndex = 0;
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            decimal amount = Convert.ToDecimal(txtPaymentAmount.Text.Trim());
            var addRequest = new AddSupplierPaymentRequest
            {
                UserId = Session.User.UserId,
                PurchaseInvoiceId = cbInvoices.MapLookUpValue().Value,
                PersonId = _personId,
                Amount = amount,
                Notes = txtNotes.Text.Trim(),
                PaymentDate = DateOnly.FromDateTime(dtpPaymentDate.Value)
            };
            var addResponse = _supplierPaymentService.Add(addRequest);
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
            lblPaymentId.Text = addResponse.Id.ToString("N0");
            btnSave.Enabled = false;
            tcContract.Enabled = false;
            return;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbInvoiceNumber_Validating(object sender, CancelEventArgs e)
        {
            if (cbInvoices.SelectedValue == null)
            {
                e.Cancel = true;
                errorProvider1.SetError(cbInvoices, Messages.PurchaseInvoiceMustBeSelected);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(cbInvoices, string.Empty);
            }
        }

        private void txtPaymentAmount_Validating(object sender, CancelEventArgs e)
        {
            string amountText = txtPaymentAmount.Text.Trim();
            decimal amount;
            bool validAmount = decimal.TryParse(amountText, out amount);
            if (!validAmount || string.IsNullOrEmpty(amountText) || amount <= 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPaymentAmount, Messages.AmountMustBePositive);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPaymentAmount, string.Empty);
            }

            if (amount > _invoiceDetails.remainingAmount)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPaymentAmount, Messages.AmountCanNotExceedRemaining);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPaymentAmount, string.Empty);
            }
        }

        private void txtPaymentAmount_TextChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = Convert.ToDecimal(txtPaymentAmount.Text) > 0 && cbInvoices.SelectedValue != null;
        }

        private void cbInvoices_SelectedIndexChanged(object sender, EventArgs e)
        {
            _invoiceDetails.purchaseInvoiceId = cbInvoices.MapLookUpValue().Value;
            _invoiceDetails.remainingAmount = _purchaseInvoiceService.GetRemainingAmount(_invoiceDetails.purchaseInvoiceId);
            lblRemainingAmount.Text = _invoiceDetails.remainingAmount?.ToString("N0");
        }
    }
}
