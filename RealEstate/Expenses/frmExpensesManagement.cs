using BusinessLayer.Building;
using BusinessLayer.Expense;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.Extensions.DependencyInjection;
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

namespace RealEstate.Expenses
{
    public partial class frmExpensesManagement : frmBase
    {
        private bool _isReportAvailable;
        private bool _isLoading = true;
        private readonly IBuildingService _buildingService;
        private readonly IExpenseService _expenseService;
        private SearchExpensesInPeriodRequest _searchRequest = new SearchExpensesInPeriodRequest();
        public frmExpensesManagement()
        {
            InitializeComponent();
            _buildingService = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            _expenseService = Program.ServiceProvider.GetRequiredService<IExpenseService>();
            if (_buildingService == null || _expenseService == null)
                return;
        }

        private async void frmExpensesManagement_Load(object sender, EventArgs e)
        {
            await SetComboboxesToDefault();
            await RefreshDateTimePickersAsync();
            await SearchExpesnesAsync(); 
        }

        private async Task SetComboboxesToDefault()
        {
            _isLoading = true;
            await FillBuildingsInCombobox();
            await FillCategoriesInCombobox();
            _isLoading = false;
        }

        private async Task SearchExpesnesAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var expenses = await _expenseService.SearchExpensesInPeriodAsync(_searchRequest);
            dgvExports.DataSource = expenses;
            RefreshCount();
            _isLoading = false;
        }

        private void RefreshCount() => lblCount.Text = dgvExports.Rows.Count.ToString("N0");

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

        private async Task FillCategoriesInCombobox()
        {
            var categories = _expenseService.GetCategoriesLookUp();
            cbCategory.FillLookUpItems(categories, Messages.AllCategories);
        }

        private async Task<GetExpensePeriodResponse> GetPeriodAsync()
        {
            var period = await _expenseService.GetPeriodAsync(new GetExpensePeriodRequest
            {
                BuildingId = ((LookupDTO)cbBuildings.SelectedItem).Id,
                SearchText = txtFilterValue.Text.Trim()
            });
            return period;
        }

        private async Task RefreshDateTimePickersAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var period = await GetPeriodAsync();
            if (period == null)
            {
                dtpEnd.Enabled = false;
                dtpStart.Enabled = false;
                btnRefresh.Enabled = false;
                btnExportExcel.Enabled = false;
                _isLoading = false;
                return;
            }
            _isReportAvailable = period != null;
            dtpStart.Enabled = _isReportAvailable;
            dtpEnd.Enabled = _isReportAvailable;
            btnRefresh.Enabled = _isReportAvailable;
            btnExportExcel.Enabled = _isReportAvailable;
            if (_isReportAvailable)
            {
                DateTime maxDate = period.MaxDate.Value.ToDateTime(TimeOnly.MinValue);
                DateTime minDate = period.MinDate.Value.ToDateTime(TimeOnly.MinValue);

                dtpEnd.MinDate = DateTimePicker.MinimumDateTime;
                dtpEnd.MaxDate = DateTimePicker.MaximumDateTime;
                dtpStart.MinDate = DateTimePicker.MinimumDateTime;
                dtpStart.MaxDate = DateTimePicker.MaximumDateTime;

                dtpStart.MaxDate = maxDate;
                dtpEnd.MaxDate = maxDate;

                dtpStart.MinDate = minDate;
                dtpEnd.MinDate = minDate;

                dtpEnd.Value = maxDate;
                dtpStart.Value = minDate;
            }
            _isLoading = false;
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            frmAddEditExpense frm = new frmAddEditExpense();
            frm.ShowDialog();
            frmExpensesManagement_Load(null, null);
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await SearchExpesnesAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            await SearchExpesnesAsync();
        }


        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvExports.Columns.Count != 10)
                throw new Exception();

            // Hidden Columns
            dgvExports.Columns[nameof(ExpensesItemResponse.ApartmentId)].Visible = false;
            dgvExports.Columns[nameof(ExpensesItemResponse.BuildingId)].Visible = false;
            dgvExports.Columns[nameof(ExpensesItemResponse.ExpenseId)].Visible = false;

            // Header Text
            dgvExports.Columns[nameof(ExpensesItemResponse.ExpenseCategory)].HeaderText = Messages.ExpensesCategory;
            dgvExports.Columns[nameof(ExpensesItemResponse.ExpenseDate)].HeaderText = Messages.ExpenseDate;
            dgvExports.Columns[nameof(ExpensesItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvExports.Columns[nameof(ExpensesItemResponse.Description)].HeaderText = Messages.Description;
            dgvExports.Columns[nameof(ExpensesItemResponse.Amount)].HeaderText = Messages.Amount;
            dgvExports.Columns[nameof(ExpensesItemResponse.FloorNumber)].HeaderText = Messages.FloorNumber;
            dgvExports.Columns[nameof(ExpensesItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;

            dgvExports.Columns[nameof(ExpensesItemResponse.BuildingName)].DisplayIndex = 0;
            dgvExports.Columns[nameof(ExpensesItemResponse.ApartmentNumber)].DisplayIndex = 1;
            dgvExports.Columns[nameof(ExpensesItemResponse.FloorNumber)].DisplayIndex = 2;
            dgvExports.Columns[nameof(ExpensesItemResponse.Description)].DisplayIndex = 3;
            dgvExports.Columns[nameof(ExpensesItemResponse.ExpenseDate)].DisplayIndex = 4;
            dgvExports.Columns[nameof(ExpensesItemResponse.ExpenseCategory)].DisplayIndex = 5;
            dgvExports.Columns[nameof(ExpensesItemResponse.Amount)].DisplayIndex = 3;
            dgvExports.Columns[nameof(ExpensesItemResponse.Description)].DisplayIndex = 6;

            // Column Widths
            dgvExports.Columns[nameof(ExpensesItemResponse.ExpenseCategory)].Width = 110;
            dgvExports.Columns[nameof(ExpensesItemResponse.ExpenseDate)].Width = 100;
            dgvExports.Columns[nameof(ExpensesItemResponse.BuildingName)].Width = 120;
            dgvExports.Columns[nameof(ExpensesItemResponse.Amount)].Width = 120;
            dgvExports.Columns[nameof(ExpensesItemResponse.Description)].Width = 430;
            dgvExports.Columns[nameof(ExpensesItemResponse.ApartmentNumber)].Width = 80;
            dgvExports.Columns[nameof(ExpensesItemResponse.FloorNumber)].Width = 60;

            // Date Format
            dgvExports.Columns[nameof(ExpensesItemResponse.ExpenseDate)]
                .DefaultCellStyle.Format = RealEstate.Global.Helpers.GlobalFormats.DataGridViewDate; ;

            // Numeric Format
            dgvExports.SetCountFormat(
                nameof(ExpensesItemResponse.Amount)
            );
        }

        private void dgvReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvExports.SetEnumFormatting(e);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvExports);
        }

        private void addExpenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddExpense.PerformClick();
        }

        private void editExpenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long expenseId = Convert.ToInt64(dgvExports.CurrentRow.Cells[nameof(ExpensesItemResponse.ExpenseId)].Value);
            frmAddEditExpense frm = new frmAddEditExpense(expenseId);
            frm.ShowDialog();
            frmExpensesManagement_Load(null, null);
        }

        private async void deleteExpenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long expenseId = (long)dgvExports.CurrentRow.Cells[nameof(ExpensesItemResponse.ExpenseId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeleteExpenseText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = await _expenseService.DeleteByIdAsync(expenseId);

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

            frmExpensesManagement_Load(sender, e);
        }

        private void cmsExpense_Opening(object sender, CancelEventArgs e)
        {
            if (dgvExports.CurrentRow == null || dgvExports.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
        }

        private async void dtpStart_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MinDate = DateOnly.FromDateTime(dtpStart.Value);
            await SearchExpesnesAsync();
        }

        private async void dtpEnd_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MaxDate = DateOnly.FromDateTime(dtpEnd.Value);
            await SearchExpesnesAsync();
        }
         

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.BuildingId = ((LookupDTO)cbBuildings.SelectedItem).Id;
            await RefreshDateTimePickersAsync();
            await SearchExpesnesAsync();
        }

        private async void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.Category = cbCategory.MapExpenseCategory();
            await SearchExpesnesAsync();
        }
    }
}
