using BusinessLayer.Apartment;
using BusinessLayer.Building;
using BusinessLayer.Expense;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RepositoryLayer.Repositories.Buildings;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Expenses
{
    public partial class frmAddEditExpense : frmBase
    {
        private enFormMode _mode;
        private long _expenseId;
        private bool _isLoading = true;
        public frmAddEditExpense()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
        }

        public frmAddEditExpense(long expenseId)
        {
            InitializeComponent();
            _expenseId = expenseId;
            _mode = enFormMode.Edit;
        }

        private async void frmAddEditExpense_Load(object sender, EventArgs e)
        {
            await SetDefaultValues();
            if (_mode == enFormMode.Edit)
            {
                await LoadData();
            }
        }

        private async Task LoadData()
        {
            var expense = await _expenseService.GetExpenseByIdAsync(_expenseId);
            if (expense == null)
            {
                MessageBox.Show(
                    Messages.ExpenseNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            txtDescription.Text = expense.Description;
            txtAmount.Text  = expense.Amount.ToString("N0");
            dtpExpenseDate.Value = expense.ExpenseDate.ToDateTime(TimeOnly.MinValue);

            cbBuildings.SelectedValue = expense.BuidlingId;
            await FillApartmentsInCombobox();
            cbCategories.SelectedValue = (long)expense.Category;
            if (expense.ApartmentId.HasValue)
            {
                cbApartments.SelectedValue = expense.ApartmentId;
            }
            else
            {
                cbApartments.SelectedIndex = 0;
            }
        }

        private async Task SetDefaultValues()
        {
            _isLoading = true;
            string? startDate = Program.Configuration.GetSection("Application").GetSection("MinDate").Value;
            if (string.IsNullOrEmpty(startDate))
                throw new Exception("Application MinDate not found in appsettings.json");

            dtpExpenseDate.MinDate = Convert.ToDateTime(startDate);
            dtpExpenseDate.Value = DateTime.UtcNow;
            dtpExpenseDate.MaxDate = DateTimePicker.MaximumDateTime;

            txtAmount.Clear();

            txtDescription.Clear();
            SetTitle();
            await FillBuildingsInCombobox();
            await FillApartmentsInCombobox();
            await FillCategoriesInCombobox();
            _isLoading = false;
        }

        private void SetTitle()
        {
            lblTitle.Text = _mode == enFormMode.Add ?
                Messages.AddExpense : Messages.EditExpense;
        }

        private async Task FillApartmentsInCombobox()
        {
            long buildingId =cbBuildings.MapLookUpValue().Value;
            var apartments = await _apartmentService.GetBuildingApartmentsLookUpItemsAsync(buildingId);
            cbApartments.FillLookUpItems(apartments, Messages.UnDefined);
        }

        private async Task FillCategoriesInCombobox()
        {
            var categories = _expenseService.GetCategoriesLookUp();
            cbCategories.FillLookUpItems(categories);
        }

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
                btnSave.Enabled = false;
            }
            cbBuildings.FillLookUpItems(buildings);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            if (_mode == enFormMode.Add)
            {
                var addRequest = new AddExpenseRequest
                {
                    Amount = Convert.ToInt64(txtAmount.Text),
                    ApartmentId = cbApartments.MapLookUpValue().Value,
                    BuidlingId =cbBuildings.MapLookUpValue().Value,
                    Category = (enExpenseCategory)(long)cbCategories.SelectedValue,
                    Description = txtDescription.Text.Trim(),
                    ExpenseDate = DateOnly.FromDateTime(dtpExpenseDate.Value),
                    UserId = Session.User.UserId
                };
                var addResponse = await _expenseService.AddAsync(addRequest);
                if (!addResponse.IsSuccess)
                {
                    MessageBox.Show(addResponse.Message,
                    Messages.FailCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(addResponse.Message,
                Messages.SuccessCaption,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
                _expenseId = addResponse.Id;
                _mode = enFormMode.Edit;
                frmAddEditExpense_Load(null, null);
                return;
            }

            var editRequest = new UpdateExpenseRequest
            {
                ExpenseId = _expenseId,
                Amount = Convert.ToInt64(txtAmount.Text),
                ApartmentId = cbApartments.MapLookUpValue().Value,
                BuidlingId = cbBuildings.MapLookUpValue() .Value,
                Category = (enExpenseCategory)(long)cbCategories.SelectedValue,
                Description = txtDescription.Text.Trim(),
                ExpenseDate = DateOnly.FromDateTime(dtpExpenseDate.Value),
                UserId = Session.User.UserId
            };
            var editResponse = await _expenseService.UpdateAsync(editRequest);
            if (!editResponse.IsSuccess)
            {
                MessageBox.Show(editResponse.Message,
            Messages.FailCaption,
              MessageBoxButtons.OK,
              MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(editResponse.Message,
              Messages.SuccessCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            frmAddEditExpense_Load(null, null);
            return;

        }
         

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            await FillApartmentsInCombobox();
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
        }

        private void txtAmount_Validating(object sender, CancelEventArgs e)
        {
            if(!string.IsNullOrEmpty(txtAmount.Text.Trim()) && Convert.ToInt64(txtAmount.Text) > 0)
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAmount, string.Empty);
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAmount, Messages.AmountMustBePositive);
            }
        }
    }
}
