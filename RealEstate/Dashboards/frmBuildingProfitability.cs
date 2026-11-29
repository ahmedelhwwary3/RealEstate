using BusinessLayer.Building;
using BusinessLayer.Report;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.Reports.DTOs;
using Microsoft.Extensions.DependencyInjection;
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

namespace RealEstate.Dashboards
{
    public partial class frmBuildingProfitability : frmBase
    {
        private bool _isReportAvailable;
        private readonly IReportService _reportService;
        private readonly IBuildingService _buildingService;
        public frmBuildingProfitability()
        {
            InitializeComponent();
            _reportService = Program.ServiceProvider.GetRequiredService<IReportService>();
            _buildingService = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            if (_buildingService == null || _reportService == null)
                return;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvReport);
        }

        private async Task RefreshDateTimePickersAsync()
        {
            var period = await GetPeriodAsync();
            if (period == null)
            {
                dtpEnd.Enabled = false;
                dtpStart.Enabled = false;
                btnRefresh.Enabled = false;
                btnExportExcel.Enabled = false;
                return;
            }

            _isReportAvailable = period.MinDate.HasValue && period.MaxDate.HasValue;
            dtpStart.Enabled = _isReportAvailable;
            dtpEnd.Enabled = _isReportAvailable;
            btnRefresh.Enabled = _isReportAvailable;
            btnExportExcel.Enabled = _isReportAvailable;
            if (_isReportAvailable)
            {
                dtpEnd.MinDate = DateTimePicker.MinimumDateTime;
                dtpEnd.MaxDate = DateTimePicker.MaximumDateTime;
                dtpStart.MinDate = DateTimePicker.MinimumDateTime;
                dtpStart.MaxDate = DateTimePicker.MaximumDateTime;

                dtpStart.MaxDate = period.MaxDate.Value;
                dtpEnd.MaxDate = period.MaxDate.Value;

                dtpStart.MinDate = period.MinDate.Value;
                dtpEnd.MinDate = period.MinDate.Value;

                dtpEnd.Value = period.MaxDate.Value;
                dtpStart.Value = period.MinDate.Value;
            }
        }

        private async Task<GetReportPeriodResponse> GetPeriodAsync()
        {
            var period = await _reportService.GetReportPeriodAsync(new GetReportPeriodRequest
            {
                BuildingId = ((LookupDTO)cbBuildings.SelectedItem).Id,
                ReportType = enReportTypeFilter.BuildingProfitability
            });
            return period;
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show(
                      Messages.InvalidDateRangeText,
                      Messages.InvalidDateRangeCaption,
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Error);
                return;
            }
            btnRefresh.Enabled = false;
            await SearchBuildingProfitAsync();
            btnRefresh.Enabled = true;
        }

        private async void frmBuildingProfitability_Load(object sender, EventArgs e)
        {
            await FillBuildingsInCombobox();
            await RefreshDateTimePickersAsync();
            await SearchBuildingProfitAsync();
        }

        private async Task FillBuildingsInCombobox()
        {
            var buildings = await _buildingService.GetBuildingsLookUpAsync();
            if (buildings.Count==0)
            {
                MessageBox.Show(
                    Messages.BuildingsNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            cbBuildings.FillLookUpItems(buildings,Messages.AllBuildings);
            cbBuildings.Enabled = buildings.Count > 0;
        }

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            await SearchBuildingProfitAsync();
        }

        private async Task SearchBuildingProfitAsync()
        {
            var request = new GetReportRequest
            {
                BuildingId = ((LookupDTO)cbBuildings.SelectedItem).Id,
                StartDate=dtpStart.Value,
                EndDate=dtpEnd.Value
            };
            var profits = await _reportService.GetBuildingProfitabilityReportAsync(request);
            dgvReport.DataSource = profits;
        }

        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvReport.Columns.Count != 9)
                throw new Exception();

            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.BuildingId)].Visible = false;

            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.BuildingName)].HeaderText = Messages.BuildingProfitabilityReportBuildingNameText;
            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.TransactionDate)].HeaderText = Messages.BuildingProfitabilityReportTransactionDateText;

            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.SalesCollected)].HeaderText = Messages.BuildingProfitabilityReportSalesCollectedText;
            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.RentCollected)].HeaderText = Messages.BuildingProfitabilityReportRentCollectedText;

            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.MaterialsCost)].HeaderText = Messages.BuildingProfitabilityReportMaterialsCostText;
            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.ExpensesTotal)].HeaderText = Messages.BuildingProfitabilityReportExpensesTotalText;

            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.Profit)].HeaderText = Messages.BuildingProfitabilityReportProfitText;
            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.Loss)].HeaderText = Messages.Loss;

            // Column Widths
            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.BuildingName)].Width = 160;
            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.TransactionDate)].Width = 110;

            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.SalesCollected)].Width = 120;
            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.RentCollected)].Width = 120;
            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.Loss)].Width = 120;

            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.MaterialsCost)].Width = 120;
            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.ExpensesTotal)].Width = 120;

            dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.Profit)].Width = 120;

            // Numeric Format
            dgvReport.SetCountFormat(
                nameof(BuildingProfitabilityReportItemResponse.SalesCollected),
                nameof(BuildingProfitabilityReportItemResponse.RentCollected),
                nameof(BuildingProfitabilityReportItemResponse.MaterialsCost),
                nameof(BuildingProfitabilityReportItemResponse.ExpensesTotal),
                nameof(BuildingProfitabilityReportItemResponse.Profit),
                 nameof(BuildingProfitabilityReportItemResponse.Loss)
            );

        }
    }
}
