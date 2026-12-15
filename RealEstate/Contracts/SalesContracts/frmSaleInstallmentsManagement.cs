using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Expenses.Enums;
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
            dgvSaleInstallments.DataSource = installments;
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvSaleInstallments.Rows.Count.ToString("N0");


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
            dgvSaleInstallments.SetEnumFormatting(e);
        }

        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvSaleInstallments.Columns.Count != 15)
                throw new Exception();

            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.ApartmentId)].Visible = false;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.BuildingId)].Visible = false;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PersonId)].Visible = false;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.SaleInstallmentId)].Visible = false;

            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.SalesContractId)].HeaderText = Messages.SaleContractId;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.InstallmentNumber)].HeaderText = Messages.InstallmentNumber;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.DueDate)].HeaderText = Messages.DueDate;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.DueAmount)].HeaderText = Messages.DueAmount;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PaidAmount)].HeaderText = Messages.PaidAmount;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.RemainingAmount)].HeaderText = Messages.RemainingAmount;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PaymentStatus)].HeaderText = Messages.PaymentStatus;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.CustomerName)].HeaderText = Messages.CustomerName;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.CustomerPhone)].HeaderText = Messages.Phone;

            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.InstallmentNumber)].Width = 90;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.DueDate)].Width = 100;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.DueAmount)].Width = 110;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PaidAmount)].Width = 110;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.RemainingAmount)].Width = 120;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.PaymentStatus)].Width = 140;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.ApartmentNumber)].Width = 100;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.BuildingName)].Width = 120;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.CustomerName)].Width = 150;
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.CustomerPhone)].Width = 110;

            dgvSaleInstallments.SetCountFormat(
                nameof(SearchSaleInstallmentItemResponse.InstallmentNumber),
                nameof(SearchSaleInstallmentItemResponse.DueAmount),
                nameof(SearchSaleInstallmentItemResponse.PaidAmount),
                nameof(SearchSaleInstallmentItemResponse.RemainingAmount),
                nameof(SearchSaleInstallmentItemResponse.SalesContractId));

            dgvSaleInstallments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvSaleInstallments);
        }

        private void addReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long personId = Convert.ToInt64(dgvSaleInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.PersonId)].Value);
            long apartmentId = Convert.ToInt64(dgvSaleInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.ApartmentId)].Value);
            long buildingId = Convert.ToInt64(dgvSaleInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.BuildingId)].Value);
            frmAddReceipt frm = new frmAddReceipt(buildingId, apartmentId, personId);
            frm.ShowDialog();
            frmSaleInstallmentsManagement_Load(sender, e);
        }

        private void cmsSaleContracts_Opening(object sender, CancelEventArgs e)
        {
            if (dgvSaleInstallments.Rows.Count == 0 || dgvSaleInstallments.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            long remainingAmount = Convert.ToInt64(dgvSaleInstallments.CurrentRow.Cells[nameof(SearchSaleInstallmentItemResponse.RemainingAmount)].Value);
            addReceiptToolStripMenuItem.Enabled = remainingAmount > 0;
        }
    }
}
