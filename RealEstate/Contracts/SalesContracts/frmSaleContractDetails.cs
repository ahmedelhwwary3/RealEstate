using BusinessLayer.Helpers;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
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

namespace RealEstate.Contracts
{
    public partial class frmSaleContractDetails : frmBase
    {
        private long _saleContractId;
        private long _apartmentId;
        private long _buildingId;
        public frmSaleContractDetails(long saleContractId )
        {
            InitializeComponent();
            _saleContractId = saleContractId; 
        }

        private void llReciepts_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmRecieptsManagement frm = new frmRecieptsManagement(_saleContractId);
            frm.ShowDialog();
        }

        private void frmContractDetails_Load(object sender, EventArgs e)
        {
            SetDefaultValues();
            LoadSaleContract();
        }

        private void LoadSaleContract()
        { 
            var contract = _saleContractService.GetContractWithInstallments(_saleContractId); 
            if (contract == null)
            {
                MessageBox.Show(
                    Messages.SaleContractNotFoundText,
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

            dgvSaleInstallments.DataSource = contract.Installments;
            if (contract.Installments.Count == 0)
            {
                dgvSaleInstallments.Enabled = false;
                btnExportExcel.Enabled = false;
                btnRefresh.Enabled = false;
                lblInstallments.Enabled = false;
            }
            _apartmentId = contract.ApartmentId;
            _buildingId = contract.BuildingId;

            lblApartment.Text = contract.ApartmentNumber;
            lblBuilding.Text = contract.BuildingName;
            lblContractAmount.Text = contract.DueAmount.ToString("N0");
            lblContractDate.Text = contract.ContractDate.ToString();
            lblCustomerName.Text = contract.CustomerName;
            lblRemaining.Text = contract.RemaingAmount.ToString("N0");
            lblTotalPaid.Text = contract.TotalPaid.ToString("N0");
            lblPaymentType.Text = contract.SaleInstallmentPaymentType.GetDisplayName();
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvSaleInstallments.Rows.Count.ToString("N0");

        private void SetDefaultValues()
        {
            lblApartment.Text = Messages.NotAvailable;
            lblContractAmount.Text = Messages.NotAvailable;
            lblContractDate.Text = Messages.NotAvailable;
            lblCustomerName.Text = Messages.NotAvailable;
            lblRemaining.Text = Messages.NotAvailable;
            lblTotalPaid.Text = Messages.NotAvailable;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmContractDetails_Load(sender, e);
        }

        private void dgvSaleInstallments_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvSaleInstallments.SetEnumFormatting(e);
        }

        private void dgvSaleInstallments_DataBindingComplete_1(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvSaleInstallments.Columns.Count != 6)
                throw new Exception();

            // Header Text
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.InstallmentNumber)].HeaderText = Messages.InstallmentNumber;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.DueAmount)].HeaderText = Messages.DueAmount;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.PaidAmount)].HeaderText = Messages.PaidAmount;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.RemainingAmount)].HeaderText = Messages.RemainingAmount;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.PaymentStatus)].HeaderText = Messages.PaymentStatus;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.DueDate)].HeaderText = Messages.DueDate;

            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.InstallmentNumber)].DisplayIndex = 0;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.DueDate)].DisplayIndex = 1;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.DueAmount)].DisplayIndex = 2;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.PaidAmount)].DisplayIndex = 3;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.RemainingAmount)].DisplayIndex = 4;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.PaymentStatus)].DisplayIndex = 5;


            // Column Widths
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.InstallmentNumber)].Width = 120;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.PaidAmount)].Width = 100;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.DueAmount)].Width = 100;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.DueDate)].Width = 100;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.PaymentStatus)].Width = 110;
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.RemainingAmount)].Width = 100;

            // Date Format
            dgvSaleInstallments.Columns[nameof(SaleContractInstallmentItemResponse.DueDate)]
                .DefaultCellStyle.Format = Global.Helpers.GlobalFormats.DataGridViewDate;

            // Numeric Format
            dgvSaleInstallments.SetCountFormat(
                nameof(SaleContractInstallmentItemResponse.DueAmount),
                nameof(SaleContractInstallmentItemResponse.PaidAmount),
                nameof(SaleContractInstallmentItemResponse.RemainingAmount)
            );
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvSaleInstallments);
        }

        private void llApartmentDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmApartmentDetails frm = new frmApartmentDetails(_apartmentId);
            frm.ShowDialog();
            frmContractDetails_Load(sender, e);
        }

        private void llBuildingDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmBuildingDetails frm = new frmBuildingDetails(_buildingId);
            frm.ShowDialog();
            frmContractDetails_Load(sender, e);
        }
    }
}
