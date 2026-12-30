using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Expenses.Enums;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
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
    public partial class frmSaleInstallmentsManagement : frmBase
    {

        private SearchSaleInstallmentsRequest _searchRequest = new SearchSaleInstallmentsRequest();
        public frmSaleInstallmentsManagement()
        {
            InitializeComponent();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchInstallments();
        }

        private void frmSaleInstallmentsManagement_Load(object sender, EventArgs e)
        {
            SetComboboxesToDefault();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInstallments();
        }

        private GetPeriodResponse? GetPeriod()
        {
            var period = _saleInstallmentService.GetPeriod(new GetSaleInstallmentsPeriodRequest
            {
                BuildingId = cbBuildings.MapLookUpValue(),
                SearchText = txtFilterValue.Text.Trim(),
                Status = cbPaymentStatus.MapEnumValue<enInstallmentPaymentStatus>()
            });
            return period;
        }

        private void SetComboboxesToDefault()
        {
            FillBuildingsInCombobox(cbBuildings);
            cbPaymentStatus.FillComboBox<enInstallmentPaymentStatus>(Messages.AllPaymentStatuses);
        }

        private void SearchInstallments()
        {
            var installments = _saleInstallmentService.SearchInstallmentsBySaleContractId(_searchRequest);
            dgvInstallments.DataSource = installments;
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvInstallments.Rows.Count.ToString("N0");


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInstallments();
        }


        private void cbPaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.InstallmentStatus = cbPaymentStatus.MapEnumValue<enInstallmentPaymentStatus>();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInstallments();
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.BuildingId = cbBuildings.MapLookUpValue();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInstallments();
        }

        private void dtpMin_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            SearchInstallments();
        }

        private void dtpMax_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            SearchInstallments();
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvInstallments.SetEnumFormatting(e);
        }

        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvInstallments.Columns.Count != 15)
                throw new Exception();

            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.ApartmentId)].Visible = false;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.BuildingId)].Visible = false;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PersonId)].Visible = false;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.SaleInstallmentId)].Visible = false;

            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.SalesContractId)].HeaderText = Messages.SaleContractId;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.InstallmentNumber)].HeaderText = Messages.InstallmentNumber;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.DueDate)].HeaderText = Messages.DueDate;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.DueAmount)].HeaderText = Messages.DueAmount;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PaidAmount)].HeaderText = Messages.PaidAmount;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.RemainingAmount)].HeaderText = Messages.RemainingAmount;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PaymentStatus)].HeaderText = Messages.PaymentStatus;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.CustomerName)].HeaderText = Messages.CustomerName;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.CustomerPhone)].HeaderText = Messages.Phone;

            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.InstallmentNumber)].Width = 70;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.DueDate)].Width = 100;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.DueAmount)].Width = 90;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PaidAmount)].Width = 90;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.RemainingAmount)].Width = 90;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PaymentStatus)].Width = 115;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.ApartmentNumber)].Width = 80;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.BuildingName)].Width = 120;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.CustomerName)].Width = 140;
            dgvInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.CustomerPhone)].Width = 100;

            dgvInstallments.SetCountFormat(
                nameof(SearchSaleInstallmentItemResponse.InstallmentNumber),
                nameof(SearchSaleInstallmentItemResponse.DueAmount),
                nameof(SearchSaleInstallmentItemResponse.PaidAmount),
                nameof(SearchSaleInstallmentItemResponse.RemainingAmount),
                nameof(SearchSaleInstallmentItemResponse.SalesContractId));

            dgvInstallments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvInstallments);
        }
         

        private void cmsSaleContracts_Opening(object sender, CancelEventArgs e)
        {
            if (dgvInstallments.Rows.Count == 0 || dgvInstallments.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            var status = (enInstallmentPaymentStatus)dgvInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.PaymentStatus)].Value;
            long contractId = Convert.ToInt64(dgvInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.SalesContractId)].Value);
            bool HasDueAmount = _saleContractService.HasDueAmount(contractId);
            addReceiptToolStripMenuItem.Enabled = HasDueAmount;
        }

        private void contractDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long saleContractId = Convert.ToInt64(dgvInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.SalesContractId)].Value);
            frmSaleContractDetails frm = new frmSaleContractDetails(saleContractId);
            frm.ShowDialog();
        }

        private void addDueReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long personId = Convert.ToInt64(dgvInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.PersonId)].Value);
            long apartmentId = Convert.ToInt64(dgvInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.ApartmentId)].Value);
            long buildingId = Convert.ToInt64(dgvInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.BuildingId)].Value);
            frmAddReceipt frm = new frmAddReceipt(buildingId, apartmentId, personId);
            frm.ShowDialog();
            frmSaleInstallmentsManagement_Load(sender, e);
        }
    }
}
