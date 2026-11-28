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
        public frmExpensesManagement()
        {
            InitializeComponent();
            _expenseService = Program.ServiceProvider.GetRequiredService<IExpenseService>();
            _buildingService = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            if (_expenseService == null || _buildingService == null)
                return;
        }

        private async void frmExpensesManagement_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            await FillBuildingsInCombobox();
            await FillCategoriesInCombobox();
            await RefreshDateTimePickersAsync();
            await RefreshExpesnesAsync();
            _isLoading = false;
        }

        private async Task RefreshExpesnesAsync()
        {
            var period = new SearchExpensesInPeriodRequest
            {
                BuildingId = ((LookupDTO)cbBuildings.SelectedItem).Id,
                SearchText = txtFilterValue.Text.Trim(),

                Category = (enExpenseCategory?)(long?)cbCategory.SelectedValue,
                MaxDate = DateOnly.FromDateTime(dtpEnd.Value),
                MinDate = DateOnly.FromDateTime(dtpStart.Value)
            };
            var expenses = await _expenseService.SearchExpensesInPeriodAsync(period);
            dgvReport.DataSource = expenses;
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvReport.Rows.Count.ToString("N0");

        private async Task FillBuildingsInCombobox()
        {
            var buildings = await _buildingService.GetBuildingsLookUpAsync();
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
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            frmAddEditExpense frm = new frmAddEditExpense();
            frm.ShowDialog();
            frmExpensesManagement_Load(null, null);
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await RefreshExpesnesAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            await RefreshDateTimePickersAsync();
            await RefreshExpesnesAsync();
        }

        private async void cbBuildings_SelectedValueChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            await RefreshDateTimePickersAsync();
            await RefreshExpesnesAsync();
        }

        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvReport.Columns.Count != 10)
                throw new Exception();

            // Hidden Columns
            dgvReport.Columns[nameof(ExpensesItemResponse.ApartmentId)].Visible = false;
            dgvReport.Columns[nameof(ExpensesItemResponse.BuildingId)].Visible = false;
            dgvReport.Columns[nameof(ExpensesItemResponse.ExpenseId)].Visible = false;

            // Header Text
            dgvReport.Columns[nameof(ExpensesItemResponse.ExpenseCategory)].HeaderText = Messages.ExpensesCategory;
            dgvReport.Columns[nameof(ExpensesItemResponse.ExpenseDate)].HeaderText = Messages.ExpenseDate;
            dgvReport.Columns[nameof(ExpensesItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvReport.Columns[nameof(ExpensesItemResponse.Description)].HeaderText = Messages.Description;
            dgvReport.Columns[nameof(ExpensesItemResponse.Amount)].HeaderText = Messages.Amount;
            dgvReport.Columns[nameof(ExpensesItemResponse.FloorNumber)].HeaderText = Messages.FloorNumber;
            dgvReport.Columns[nameof(ExpensesItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;

            dgvReport.Columns[nameof(ExpensesItemResponse.BuildingName)].DisplayIndex = 0;
            dgvReport.Columns[nameof(ExpensesItemResponse.ApartmentNumber)].DisplayIndex = 1;
            dgvReport.Columns[nameof(ExpensesItemResponse.FloorNumber)].DisplayIndex = 2;
            dgvReport.Columns[nameof(ExpensesItemResponse.Description)].DisplayIndex = 3;
            dgvReport.Columns[nameof(ExpensesItemResponse.ExpenseDate)].DisplayIndex = 4;
            dgvReport.Columns[nameof(ExpensesItemResponse.ExpenseCategory)].DisplayIndex = 5;
            dgvReport.Columns[nameof(ExpensesItemResponse.Amount)].DisplayIndex = 3;
            dgvReport.Columns[nameof(ExpensesItemResponse.Description)].DisplayIndex = 6;

            // Column Widths
            dgvReport.Columns[nameof(ExpensesItemResponse.ExpenseCategory)].Width = 110;
            dgvReport.Columns[nameof(ExpensesItemResponse.ExpenseDate)].Width = 100;
            dgvReport.Columns[nameof(ExpensesItemResponse.BuildingName)].Width = 120;
            dgvReport.Columns[nameof(ExpensesItemResponse.Amount)].Width = 120;
            dgvReport.Columns[nameof(ExpensesItemResponse.Description)].Width = 430;
            dgvReport.Columns[nameof(ExpensesItemResponse.ApartmentNumber)].Width = 80;
            dgvReport.Columns[nameof(ExpensesItemResponse.FloorNumber)].Width = 60;

            // Date Format
            dgvReport.Columns[nameof(ExpensesItemResponse.ExpenseDate)]
                .DefaultCellStyle.Format = "yyyy/MM/dd";

            // Numeric Format
            dgvReport.SetCountFormat(
                nameof(ExpensesItemResponse.Amount)
            );
        }

        private void dgvReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvReport.FormatEnumCells(e);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvReport);
        }

        private void addExpenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddExpense.PerformClick();
        }

        private void editExpenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long expenseId = Convert.ToInt64(dgvReport.CurrentRow.Cells[nameof(ExpensesItemResponse.ExpenseId)].Value);
            frmAddEditExpense frm = new frmAddEditExpense(expenseId);
            frm.ShowDialog();
            frmExpensesManagement_Load(null, null);
        }

        private async void deleteExpenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long expenseId = (long)dgvReport.CurrentRow.Cells[nameof(ExpensesItemResponse.ExpenseId)].Value;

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

            btnRefresh.PerformClick();
        }

        private void cmsExpense_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
