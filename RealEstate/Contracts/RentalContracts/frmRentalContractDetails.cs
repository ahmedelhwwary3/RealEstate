using BusinessLayer.Helpers;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using RealEstate.Buildings;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.Reciepts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstate.Contracts.RentalContracts
{
    public partial class frmRentalContractDetails : frmBase
    {
        private long _rentalContractId;
        private long _apartmentId;
        private long _buildingId;
        public frmRentalContractDetails(long rentalContractId )
        {
            InitializeComponent();
            _rentalContractId = rentalContractId; 
        }

        private void frmRentalContractDetails_Load(object sender, EventArgs e)
        {
            SetDefaultValues();
            LoadSaleContract();
        }

        private void SetDefaultValues()
        {
            lblApartmentNumber.Text = Messages.NotAvailable;
            lblBuilidng.Text = Messages.NotAvailable;
            lblRentAmount.Text = Messages.NotAvailable;
            lblContractDate.Text = Messages.NotAvailable;
            lblCustomerName.Text = Messages.NotAvailable;
            lblRemaining.Text = Messages.NotAvailable;
            lblTotalPaid.Text = Messages.NotAvailable;
            lblReturnDate.Text = Messages.NotAvailable;
            lblActualTerminationDate.Text = Messages.NotAvailable;
            lblDeliveryDate.Text = Messages.NotAvailable;
            lblDepositSettlementDate.Text = Messages.NotAvailable;
            lblReturnDate.Text = Messages.NotAvailable;
            lblStartDate.Text = Messages.NotAvailable;
            lblEndDate.Text = Messages.NotAvailable;
            lblTotalDueAmount.Text = Messages.NotAvailable;
            lblDurationMonths.Text = Messages.NotAvailable;
            lblNotes.Text = Messages.NotAvailable; 
        }


        private void LoadSaleContract()
        { 
            var contract = _rentalContractService.GetContractWithInstallments(_rentalContractId); 
            if (contract == null)
            {
                MessageBox.Show(
                    Messages.RentalContractNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error); 
                llReciepts.Enabled = false;
                llApartmentDetails.Enabled = false;
                llBuildingDetails.Enabled = false;
                btnRefresh.Enabled = false;
                btnExportExcel.Enabled = false;
                return;
            }

            dgvRentalInstallments.DataSource = contract.Installments;
            if (contract.Installments.Count == 0)
            {
                dgvRentalInstallments.Enabled = false;
                btnExportExcel.Enabled = false;
                btnRefresh.Enabled = false;
                lblInstallments.Enabled = false;
            }
            _apartmentId = contract.ApartmentId;
            _buildingId = contract.BuildingId;

            lblApartmentNumber.Text = contract.ApartmentNumber;
            lblBuilidng.Text = contract.BuildingName;
            lblCustomerName.Text = contract.CustomerName;
            lblNotes.Text = contract.Notes;
            lblDurationMonths.Text = contract.DurationMonths.ToString("N0");
            lblRemaining.Text = contract.RemaingAmount.ToString("N0");
            lblTotalPaid.Text = contract.TotalPaid.ToString("N0");
            lblRentAmount.Text = contract.RentAmount.ToString("N0");
            lblTotalDueAmount.Text = contract.TotalDueAmount.ToString("N0");
            lblDepositRefundedAmount.Text = contract.DepositRefundedAmount?.ToString("N0");
            lblDepositAmount.Text = contract.SecurityDepositAgreed.ToString("N0");
            lblContractDate.Text = contract.ContractDate.ToString();
            lblStartDate.Text = contract.StartDate.ToString();
            lblEndDate.Text = contract.FirstDueDate.ToString(); 
            lblEndDate.Text = contract.EndDate.ToString();
            lblActualTerminationDate.Text = contract.ActualTerminationDate.ToString();
            lblDeliveryDate.Text = contract.DeliveryDate.ToString();
            lblDepositSettlementDate.Text = contract.DepositSettlementDate.ToString();
            lblReturnDate.Text = contract.ReturnDate.ToString(); 
            lblRentalContractStatus.Text = contract.Status.GetDisplayName();
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvRentalInstallments.Rows.Count.ToString("N0");

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmRentalContractDetails_Load(sender, e);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvRentalInstallments);
        }

        private void dgvSaleInstallments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvRentalInstallments.Columns.Count != 8)
                throw new Exception();

            // Header Text
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.InstallmentNumber)].HeaderText = Messages.InstallmentNumber;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.DueDate)].HeaderText = Messages.DueDate;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PeriodStartDate)].HeaderText = Messages.PeriodStartDate;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PeriodEndDate)].HeaderText = Messages.PeriodEndDate;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.DueAmount)].HeaderText = Messages.DueAmount;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PaidAmount)].HeaderText = Messages.PaidAmount;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.RemainingAmount)].HeaderText = Messages.RemainingAmount;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PayStatus)].HeaderText = Messages.PaymentStatus;

            // Display Index
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.InstallmentNumber)].DisplayIndex = 0;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.DueDate)].DisplayIndex = 1;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PeriodStartDate)].DisplayIndex = 2;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PeriodEndDate)].DisplayIndex = 3;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.DueAmount)].DisplayIndex = 4;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PaidAmount)].DisplayIndex = 5;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.RemainingAmount)].DisplayIndex = 6;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PayStatus)].DisplayIndex = 7;

            // Column Widths
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.InstallmentNumber)].Width = 100;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.DueDate)].Width = 100;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PeriodStartDate)].Width = 110;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PeriodEndDate)].Width = 110;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.DueAmount)].Width = 100;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PaidAmount)].Width = 100;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.RemainingAmount)].Width = 100;
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PayStatus)].Width = 110;

            // Date Formats
            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.DueDate)]
                .DefaultCellStyle.Format = Global.Helpers.GlobalFormats.DataGridViewDate;

            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PeriodStartDate)]
                .DefaultCellStyle.Format = Global.Helpers.GlobalFormats.DataGridViewDate;

            dgvRentalInstallments.Columns[nameof(RentalContractInstallmentItemResponse.PeriodEndDate)]
                .DefaultCellStyle.Format = Global.Helpers.GlobalFormats.DataGridViewDate;

            // Numeric Format
            dgvRentalInstallments.SetCountFormat(
                nameof(RentalContractInstallmentItemResponse.DueAmount),
                nameof(RentalContractInstallmentItemResponse.PaidAmount),
                nameof(RentalContractInstallmentItemResponse.RemainingAmount)
            );
        }

        private void dgvSaleInstallments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvRentalInstallments.SetEnumFormatting(e);
        }

        private void llReciepts_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRecieptsManagement frm = new frmRecieptsManagement(_rentalContractId);
            frm.ShowDialog();
        } 

        private void llApartmentDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmApartmentDetails frm = new frmApartmentDetails(_apartmentId);
            frm.ShowDialog();
            frmRentalContractDetails_Load(sender, e);
        }

        private void llBuildingDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmBuildingDetails frm = new frmBuildingDetails(_buildingId);
            frm.ShowDialog();
            frmRentalContractDetails_Load(sender, e);
        }
    }
}
