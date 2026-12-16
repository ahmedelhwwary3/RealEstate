using BusinessLayer.Helpers;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using RealEstate.Buildings;
using RealEstate.Contracts;
using RealEstate.Contracts.RentalContracts;
using RealEstate.Global.Controls;
using RealEstate.Global.Helpers;
using RealEstate.People;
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

namespace RealEstate.Reciepts
{
    public partial class frmReceiptDetails : frmBase
    {
        private long _receiptAllocationId;
        private long _personId;
        private long _apartmentId;
        private (enContractType type, long contractId) _contract;  
        public frmReceiptDetails(long receiptAllocationId)
        {
            InitializeComponent();
            _receiptAllocationId = receiptAllocationId;
        }

        private void frmReceiptDetails_Load(object sender, EventArgs e)
        { 
            SetDefaultValues();
            LoadSaleContract();
        }

        private void SetDefaultValues()
        {
            lblPersonId.Text = Messages.NotAvailable;
            lblContractType.Text = Messages.NotAvailable;
            lblBuildingName.Text = Messages.NotAvailable;
            lblReceiptNumber.Text = Messages.NotAvailable;
            lblAmount.Text = Messages.NotAvailable;
            lblApartmentNumber.Text = Messages.NotAvailable;
            lblContractId.Text = Messages.NotAvailable;
            lblFullName.Text = Messages.NotAvailable;
            lblNotes.Text = string.Empty;
            lblReceiptDate.Text = Messages.NotAvailable;
            lblAllocationType.Text = Messages.NotAvailable;
        }

        private void LoadSaleContract()
        {
            var receipt = _receiptService.GetReceiptByAllocationId(_receiptAllocationId);
            if (receipt == null)
            {
                MessageBox.Show(
                    Messages.ReceiptNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                llApartmentDetails.Enabled = false;
                llPersonDetails.Enabled = false;
                llContractDetails.Enabled = false;
                return;
            }
            _personId = receipt.PersonId;
            _apartmentId = receipt.ApartmentId;
            _contract.type = receipt.ContractType;
            _contract.contractId = receipt.ContractType == enContractType.Rental ? 
                receipt.RentalContractId.Value : receipt.SalesContractId.Value;

            lblPersonId.Text = receipt.PersonId.ToString("N0");
            lblContractType.Text = receipt.ContractType.GetDisplayName();
            lblAllocationType.Text = receipt.AllocationType.GetDisplayName();
            lblBuildingName.Text = receipt.BuildingName;
            lblReceiptNumber.Text = receipt.ReceiptNumber;
            lblAmount.Text = receipt.Amount.ToString("N0");
            lblApartmentNumber.Text = receipt.ApartmentNumber;
            lblContractId.Text = receipt.ContractType == enContractType.Rental ?
                receipt.RentalContractId?.ToString("N0") : receipt.SalesContractId?.ToString("N0");
            lblFullName.Text = receipt.FullName;
            lblNotes.Text = receipt.Notes;
            lblReceiptDate.Text = receipt.ReceiptDate.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llApartmentDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmApartmentDetails frm = new frmApartmentDetails(_apartmentId);
            frm.ShowDialog();
        }

        private void llPersonDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails(_personId);
            frm.ShowDialog();
        }

        private void llContractDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_contract.type == enContractType.Sale)
            {
                frmSaleContractDetails frmSale = new frmSaleContractDetails(_contract.contractId);
                frmSale.ShowDialog();
                return;
            }

            frmRentalContractDetails frm = new frmRentalContractDetails(_contract.contractId);
            frm.ShowDialog();
        }
    }
}
