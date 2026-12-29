using BusinessLayer.Building;
using BusinessLayer.SalesContract;
using DataAccessLayer.DTOs;
using DataAccessLayer.Helpers;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using DataAccessLayer.Repositories.Users.Enums;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Expenses;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.Reciepts;
using SmartPOS_UILayer.Global;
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
    public partial class frmSalesContrantsManagement : frmBase
    {
        private SearchSalesContractsRequest _searchRequest = new SearchSalesContractsRequest();
        public frmSalesContrantsManagement()
        {
            InitializeComponent();
        }

        private void frmSalesContrants_Load(object sender, EventArgs e)
        {
            SetComboboxesToDefault();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            RefreshSaleContracts();
        }


        private void SetComboboxesToDefault()
        {
            FillBuildingsInCombobox(cbBuildings);
            cbPayementType.FillComboBox<enSalePaymentType>(Messages.AllSalePaymentTypes);
        }

        private void RefreshSaleContracts()
        { 
            var contracts = _saleContractService.SearchSalesContractsInPeriod(_searchRequest);
            dgvContracts.DataSource = contracts;
            RefreshCount(); 
        }

        private void RefreshCount() => lblCount.Text = dgvContracts.Rows.Count.ToString("N0");

        private GetPeriodResponse? GetPeriod()
        { 
            var period = _saleContractService.GetPeriod(new GetSaleContractsPeriondRequest
            {
                BuildingId = cbBuildings.MapLookUpValue(),
                SearchText = txtFilterValue.Text.Trim()
            }); 
            return period;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            RefreshSaleContracts();
        }

        private void dtpStart_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            RefreshSaleContracts();
        }

        private void dtpEnd_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            RefreshSaleContracts();
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.BuildingId = cbBuildings.MapLookUpValue();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            RefreshSaleContracts();
        }


        private void cbPayementType_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.PaymentType = cbPayementType.MapEnumValue<enSalePaymentType>();
            RefreshSaleContracts();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            frmAddEditSaleContract frm = new frmAddEditSaleContract();
            frm.ShowDialog();
            frmSalesContrants_Load(sender, e);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvContracts);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSaleContracts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvContracts.Columns.Count != 14)
                throw new Exception();

            // Hidden Columns
            dgvContracts.Columns[nameof(SaleContractItemResponse.ApartmentId)].Visible = false;
            dgvContracts.Columns[nameof(SaleContractItemResponse.BuildingId)].Visible = false;
            dgvContracts.Columns[nameof(SaleContractItemResponse.PersonId)].Visible = false;

            // Header Text
            dgvContracts.Columns[nameof(SaleContractItemResponse.SaleContractId)].HeaderText = Messages.SaleContractId;
            dgvContracts.Columns[nameof(SaleContractItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;
            dgvContracts.Columns[nameof(SaleContractItemResponse.PersonName)].HeaderText = Messages.CustomerName;
            dgvContracts.Columns[nameof(SaleContractItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvContracts.Columns[nameof(SaleContractItemResponse.ContractDate)].HeaderText = Messages.ContractDate;
            dgvContracts.Columns[nameof(SaleContractItemResponse.ContractPrice)].HeaderText = Messages.ContractPrice;
            dgvContracts.Columns[nameof(SaleContractItemResponse.DownPayment)].HeaderText = Messages.DownPayment;
            dgvContracts.Columns[nameof(SaleContractItemResponse.PaidAmount)].HeaderText = Messages.PaidAmount;
            dgvContracts.Columns[nameof(SaleContractItemResponse.RemainingAmount)].HeaderText = Messages.RemainingAmount;
            dgvContracts.Columns[nameof(SaleContractItemResponse.NationalId)].HeaderText = Messages.NationalId;
            dgvContracts.Columns[nameof(SaleContractItemResponse.SalePaymentType)].HeaderText = Messages.SalePaymentType;

            dgvContracts.Columns[nameof(SaleContractItemResponse.SaleContractId)].DisplayIndex = 0;
            dgvContracts.Columns[nameof(SaleContractItemResponse.ApartmentNumber)].DisplayIndex = 1;
            dgvContracts.Columns[nameof(SaleContractItemResponse.PersonName)].DisplayIndex = 2;
            dgvContracts.Columns[nameof(SaleContractItemResponse.BuildingName)].DisplayIndex = 3;
            dgvContracts.Columns[nameof(SaleContractItemResponse.PersonName)].DisplayIndex = 4;
            dgvContracts.Columns[nameof(SaleContractItemResponse.NationalId)].DisplayIndex = 5;
            dgvContracts.Columns[nameof(SaleContractItemResponse.ContractPrice)].DisplayIndex = 6;
            dgvContracts.Columns[nameof(SaleContractItemResponse.DownPayment)].DisplayIndex = 7;
            dgvContracts.Columns[nameof(SaleContractItemResponse.PaidAmount)].DisplayIndex = 8;
            dgvContracts.Columns[nameof(SaleContractItemResponse.RemainingAmount)].DisplayIndex = 9;
            dgvContracts.Columns[nameof(SaleContractItemResponse.ContractDate)].DisplayIndex = 10;
            dgvContracts.Columns[nameof(SaleContractItemResponse.SalePaymentType)].DisplayIndex = 11;


            // Column Widths
            dgvContracts.Columns[nameof(SaleContractItemResponse.SaleContractId)].Width = 60;
            dgvContracts.Columns[nameof(SaleContractItemResponse.ApartmentNumber)].Width = 65;
            dgvContracts.Columns[nameof(SaleContractItemResponse.BuildingName)].Width = 110;
            dgvContracts.Columns[nameof(SaleContractItemResponse.PersonName)].Width = 150;
            dgvContracts.Columns[nameof(SaleContractItemResponse.SalePaymentType)].Width = 100;
            dgvContracts.Columns[nameof(SaleContractItemResponse.ContractDate)].Width = 100;
            dgvContracts.Columns[nameof(SaleContractItemResponse.ContractPrice)].Width = 90;
            dgvContracts.Columns[nameof(SaleContractItemResponse.DownPayment)].Width = 90;
            dgvContracts.Columns[nameof(SaleContractItemResponse.RemainingAmount)].Width = 90;
            dgvContracts.Columns[nameof(SaleContractItemResponse.PaidAmount)].Width = 90;

            // Date Format
            dgvContracts.Columns[nameof(SaleContractItemResponse.ContractDate)]
                .DefaultCellStyle.Format = Global.Helpers.GlobalFormats.DataGridViewDate;

            // Numeric Format
            dgvContracts.SetCountFormat(
                nameof(SaleContractItemResponse.ContractPrice), 
                nameof(SaleContractItemResponse.SaleContractId),
                nameof(SaleContractItemResponse.RemainingAmount),
                nameof(SaleContractItemResponse.PaidAmount),
                nameof(SaleContractItemResponse.DownPayment)
            );
        }

        private void dgvSaleContracts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvContracts.SetEnumFormatting(e);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long saleContractId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(SaleContractItemResponse.SaleContractId)].Value);
            if (MessageBox.Show(
                 Messages.ConfirmDeleteSaleContractText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _saleContractService.DeleteWithRecieptsAndInstalllments(saleContractId, Session.User.UserId);

            if (!response.IsSuccess)
            {
                MessageBox.Show(response.Message,
                Messages.FailCaption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(response.Message,
                    Messages.SuccessCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            frmSalesContrants_Load(sender, e);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long saleContractId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(SaleContractItemResponse.SaleContractId)].Value);
            long personId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(SaleContractItemResponse.PersonId)].Value);
            frmAddEditSaleContract frm = new frmAddEditSaleContract(saleContractId, personId);
            frm.ShowDialog();
            frmSalesContrants_Load(sender, e);
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddSaleContract.PerformClick();
        }

        private void cmsSaleContracts_Opening(object sender, CancelEventArgs e)
        {
            if (dgvContracts.CurrentRow == null || dgvContracts.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            long contractId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(SaleContractItemResponse.SaleContractId)].Value); 
            bool  HasDueAmount = _saleContractService.HasDueAmount(contractId);
            addReceiptToolStripMenuItem.Enabled = HasDueAmount;
            editToolStripMenuItem.Enabled = Session.User.UserType == enUserType.Admin;
            deleteToolStripMenuItem.Enabled = Session.User.UserType == enUserType.Admin;
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long saleContractId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(SaleContractItemResponse.SaleContractId)].Value);  
            frmSaleContractDetails frm = new frmSaleContractDetails(saleContractId);
            frm.ShowDialog();
        }

        private void addReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long personId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(SaleContractItemResponse.PersonId)].Value);
            long apartmentId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(SaleContractItemResponse.ApartmentId)].Value);
            long buildingId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(SaleContractItemResponse.BuildingId)].Value);
            frmAddReceipt frm = new frmAddReceipt(buildingId, apartmentId, personId);
            frm.ShowDialog();
            frmSalesContrants_Load(sender,e);
        }
    }
}
