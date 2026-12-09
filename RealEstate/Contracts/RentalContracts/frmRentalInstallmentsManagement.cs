using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Contracts.RentalContracts
{
    public partial class frmRentalInstallmentsManagement : frmBase
    {
        private SearchRentalInstallmentsInPeriodRequest _searchRequest = new SearchRentalInstallmentsInPeriodRequest();
        public frmRentalInstallmentsManagement()
        {
            InitializeComponent();
        }

        private async void frmRentalInstallmentsManagement_Load(object sender, EventArgs e)
        {
            await SetComboboxesToDefault();
            await RefreshDateTimePickersAsync(GetPeriodAsync, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            await SearchInstallmentsAsync();
        }

        private async Task SetComboboxesToDefault()
        { 
            await FillBuildingsInCombobox(cbBuildings,true);
            cbPaymentStatus.FillComboBox<enInstallmentPaymentStatus>(Messages.AllPaymentStatuses); 
        }

        private async Task SearchInstallmentsAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var installments = await _rentalInstallmentService.SearchInstallmentsInPeriodAsync(_searchRequest);
            dgvSaleInstallments.DataSource = installments;
            RefreshCount();
            _isLoading = false;
        }

        private void RefreshCount() => lblCount.Text = dgvSaleInstallments.Rows.Count.ToString("N0");

        private async Task<GetPeriodResponse?> GetPeriodAsync()
        {
            _isLoading = true;
            var period = await _saleInstallmentService.GetPeriodAsync(new GetSaleInstallmentsPeriodRequest
            {
                BuildingId = cbBuildings.MapLookUpValue(),
                SearchText = txtFilterValue.Text.Trim(),
                Status = cbPaymentStatus.MapEnumValue<enInstallmentPaymentStatus>()
            });
            _isLoading = false;
            return period;
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await SearchInstallmentsAsync();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvSaleInstallments);
        }

        private async void dtpMin_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            await SearchInstallmentsAsync();
        }

        private async void dtpMax_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            await SearchInstallmentsAsync();
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            await RefreshDateTimePickersAsync(GetPeriodAsync, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            await SearchInstallmentsAsync();
        }

        private async void cbPaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.InstallmentStatus = cbPaymentStatus.MapEnumValue<enInstallmentPaymentStatus>();
            await RefreshDateTimePickersAsync(GetPeriodAsync, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            await SearchInstallmentsAsync();
        }

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.BuildingId = cbBuildings.MapLookUpValue();
            await RefreshDateTimePickersAsync(GetPeriodAsync, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            await SearchInstallmentsAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSaleInstallments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvSaleInstallments.Columns.Count != 12)
                throw new Exception();

            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.RentalInstallmentId)].Visible = false;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.BuildingId)].Visible = false;

            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.RentalContractId)].HeaderText = Messages.RentalContractId;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonId)].HeaderText = Messages.PersonId;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.InstallmentNumber)].HeaderText = Messages.InstallmentNumber;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodStartDate)].HeaderText = Messages.PeriodStartDate;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodEndDate)].HeaderText = Messages.PeriodEndDate;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.DueDate)].HeaderText = Messages.DueDate;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.Amount)].HeaderText = Messages.Amount;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.Status)].HeaderText = Messages.PaymentStatus;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonName)].HeaderText = Messages.CustomerName;

            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.InstallmentNumber)].Width = 90;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonId)].Width = 60;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodStartDate)].Width = 110;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodEndDate)].Width = 110;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.DueDate)].Width = 100;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.Amount)].Width = 120;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.Status)].Width = 160;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.BuildingName)].Width = 140;
            dgvSaleInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonName)].Width = 150;

            dgvSaleInstallments.SetCountFormat(
                nameof(RentalInstallmentInPeriodItemResponse.InstallmentNumber),
                nameof(RentalInstallmentInPeriodItemResponse.Amount),
                nameof(RentalInstallmentInPeriodItemResponse.PersonId));

            dgvSaleInstallments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void dgvSaleInstallments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvSaleInstallments.SetEnumFormatting(e);
        }
    }
}
