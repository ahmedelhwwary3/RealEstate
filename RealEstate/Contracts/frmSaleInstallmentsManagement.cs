using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Expenses.Enums;
using DataAccessLayer.Repositories.RentalContracts.Enums;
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

namespace RealEstate.Contracts
{
    public partial class frmSaleInstallmentsManagement : frmBase
    {
        private bool _isLoading = true;
        private bool _isReportAvailable = false;

        private SearchSaleInstallmentsRequest _searchRequest = new SearchSaleInstallmentsRequest();
        public frmSaleInstallmentsManagement()
        {
            InitializeComponent();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await SearchInstallmentsAsync();
        }

        private async void frmSaleInstallmentsManagement_Load(object sender, EventArgs e)
        {
            await SetComboboxesToDefault();
            await RefreshDateTimePickersAsync();
            await SearchInstallmentsAsync();
        }

        private async Task RefreshDateTimePickersAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var period = await _saleInstallmentService.GetPeriodAsync(new GetSaleInstallmentsPeriodRequest
            {
                BuildingId = cbBuildings.MapLookUpValue(),
                SearchText = txtFilterValue.Text.Trim(),
                Status = cbPaymentStatus.MapEnumValue<enInstallmentPaymentStatus>()
            });

            if (period == null)
            {
                dtpMax.Enabled = false;
                dtpMin.Enabled = false;
                btnRefresh.Enabled = false;
                btnExportExcel.Enabled = false; 
                _isLoading = false;
                return;
            }
            _isReportAvailable = period != null;
            dtpMin.Enabled = _isReportAvailable;
            dtpMax.Enabled = _isReportAvailable;
            btnRefresh.Enabled = _isReportAvailable;
            btnExportExcel.Enabled = _isReportAvailable;
            if (_isReportAvailable)
            {
                DateTime maxDate = period.MaxDate.Value.ToDateTime(TimeOnly.MinValue);
                DateTime minDate = period.MinDate.Value.ToDateTime(TimeOnly.MinValue);

                dtpMin.MinDate = DateTimePicker.MinimumDateTime;
                dtpMin.MaxDate = DateTimePicker.MaximumDateTime;

                dtpMax.MinDate = DateTimePicker.MinimumDateTime;
                dtpMax.MaxDate = DateTimePicker.MaximumDateTime;

                // Set minimum and maximum limits
                dtpMin.MinDate = minDate;
                dtpMin.MaxDate = maxDate;

                dtpMax.MinDate = minDate;
                dtpMax.MaxDate = maxDate;

                // Set selected values
                dtpMin.Value = minDate;
                dtpMax.Value = maxDate;
            } 
            _isLoading = false;

        } 


        private async Task SetComboboxesToDefault()
        {
            _isLoading = true;
            await FillBuildingsInCombobox();
            cbPaymentStatus.FillComboBox<enInstallmentPaymentStatus>(Messages.AllPaymentStatuses);
            _isLoading = false;
        }

        private async Task SearchInstallmentsAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var installments = await _saleInstallmentService.SearchInstallmentsBySaleContractIdAsync(_searchRequest);
            dgvSaleInstallments.DataSource = installments;
            RefreshCount();
            _isLoading = false;
        }

        private void RefreshCount() => lblCount.Text = dgvSaleInstallments.Rows.Count.ToString("N0");

        private async Task FillBuildingsInCombobox()
        {  
            var buildings = await _buildingService.GetBuildingsLookUpAsync();
            if (buildings.Count == 0)
            {
                MessageBox.Show(
                    Messages.BuildingsNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                cbBuildings.Enabled = false;
                return;
            }
            cbBuildings.FillLookUpItems(buildings, Messages.AllBuildings);  
        }
          
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            await RefreshDateTimePickersAsync();
            await SearchInstallmentsAsync();
        }

        private async void cbPaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _searchRequest.InstallmentStatus = cbPaymentStatus.MapEnumValue<enInstallmentPaymentStatus>();
            await RefreshDateTimePickersAsync();
            await SearchInstallmentsAsync();
        }

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _searchRequest.BuildingId = cbBuildings.MapLookUpValue();
            await RefreshDateTimePickersAsync();
            await SearchInstallmentsAsync();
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
            dgvSaleInstallments.Columns[nameof(SearchSaleInstallmentItemResponse.SaleInstallmentId)].Visible=false;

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
    }
}
