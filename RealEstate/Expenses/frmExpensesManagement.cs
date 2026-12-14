using BusinessLayer.Building;
using BusinessLayer.Expense;
using DataAccessLayer.DTOs; 
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Expenses.Enums;
using DataAccessLayer.Repositories.Reports.DTOs;
using DataAccessLayer.Repositories.Reports.Enums;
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
using System.Windows.Forms;

namespace RealEstate.Expenses
{
    public partial class frmExpensesManagement : frmBase
    { 
        private SearchExpensesInPeriodRequest _searchRequest = new SearchExpensesInPeriodRequest();
        public frmExpensesManagement()
        {
            InitializeComponent(); 
        }

        private void frmExpensesManagement_Load(object sender, EventArgs e)
        {
            SetComboboxesToDefault();
            RefreshDateTimePickers(GetPeriod, dtpMin,dtpMax, btnRefresh, btnExportExcel);
            SearchExpesnes();
        }

        private void SetComboboxesToDefault()
        {
            _isLoading = true;
            FillBuildingsInCombobox(cbBuildings);
            cbCategory.FillComboBox<enExpenseCategory>(Messages.AllCategories);
            _isLoading = false;
        }

        private void SearchExpesnes()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var expenses = _expenseService.SearchExpensesInPeriod(_searchRequest);
            dgvExports.DataSource = expenses;
            RefreshCount();
            _isLoading = false;
        }

        private void RefreshCount() => lblCount.Text = dgvExports.Rows.Count.ToString("N0");
          
        private GetPeriodResponse GetPeriod()
        { 
            _isLoading = true;
            var period = _expenseService.GetPeriod(new GetExpensePeriodRequest
            {
                BuildingId = cbBuildings.MapLookUpValue(),
                SearchText = txtFilterValue.Text.Trim()
            });

            _isLoading = false;
            return period;
        } 

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            frmAddEditExpense frm = new frmAddEditExpense();
            frm.ShowDialog();
            frmExpensesManagement_Load(null, null);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchExpesnes();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            SearchExpesnes();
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

        private void deleteExpenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long expenseId = (long)dgvExports.CurrentRow.Cells[nameof(ExpensesItemResponse.ExpenseId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeleteExpenseText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _expenseService.DeleteById(expenseId);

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

        private void dtpStart_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            SearchExpesnes();
        }

        private void dtpEnd_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            SearchExpesnes();
        }
         

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.BuildingId = cbBuildings.MapLookUpValue();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchExpesnes();
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.Category = cbCategory.MapEnumValue<enExpenseCategory>();
            SearchExpesnes();
        }
    }
}
