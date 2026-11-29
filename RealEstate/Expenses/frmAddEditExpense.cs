using BusinessLayer.Apartment;
using BusinessLayer.Building;
using BusinessLayer.Expense;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.Extensions.DependencyInjection;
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
        private readonly IApartmentService _apartmentService;
        private readonly IBuildingService _buildingService;
        private readonly IExpenseService _expenseService;
        private long _expenseId; 
        private bool _isLoading=true; 
        public frmAddEditExpense()
        {
            InitializeComponent();
            _expenseService
            = Program.ServiceProvider.GetRequiredService<IExpenseService>();
            _buildingService
            = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            _apartmentService
            = Program.ServiceProvider.GetRequiredService<IApartmentService>();
            if (_apartmentService == null || _buildingService == null||_expenseService==null)
                return;
            _mode = enFormMode.Add;  
        }

        public frmAddEditExpense(long expenseId)
        {
            InitializeComponent();
            _expenseService
          = Program.ServiceProvider.GetRequiredService<IExpenseService>();
            _buildingService
            = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            _apartmentService
            = Program.ServiceProvider.GetRequiredService<IApartmentService>();
            if (_apartmentService == null || _buildingService == null || _expenseService == null)
                return;
            _expenseId = expenseId;
            _mode = enFormMode.Edit;  
        }

        private async void frmAddEditExpense_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            await SetDefaultValues();
            if (_mode == enFormMode.Edit)
            {
                await LoadData();
            }
            _isLoading = false;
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
            nudAmount.Value = expense.Amount;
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
            string? startDate = Program.Configuration.GetSection("Application").GetSection("StartDate").Value;
            if (string.IsNullOrEmpty(startDate))
                throw new Exception("Application StartDate not found in appsettings.json");

            dtpExpenseDate.MinDate = Convert.ToDateTime(startDate);
            dtpExpenseDate.Value = DateTime.UtcNow;
            dtpExpenseDate.MaxDate = DateTimePicker.MaximumDateTime;

            nudAmount.Increment = 50;
            nudAmount.Minimum = 0;
            nudAmount.Maximum = decimal.MaxValue;
            nudAmount.Value = 0;

            txtDescription.Clear();
            SetTitle();

            await FillBuildingsInCombobox();
            await FillApartmentsInCombobox();
            await FillCategoriesInCombobox();
        }

        private void SetTitle()
        {
            lblTitle.Text = _mode == enFormMode.Add ?
                Messages.AddExpense : Messages.EditExpense;
        }

        private async Task FillApartmentsInCombobox()
        {
            long buildingId = ((LookupDTO)cbBuildings.SelectedItem).Id.Value;
            var apartments = await _apartmentService.GetBuildingApartmentsLookUpItemsAsync(buildingId);
            cbApartments.FillLookUpItems(apartments,Messages.UnDefined);
        }

        private async Task FillCategoriesInCombobox()
        {
            var categories = _expenseService.GetCategoriesLookUp();
            cbCategories.FillLookUpItems(categories);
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
                    Amount = nudAmount.Value,
                    ApartmentId = ((LookupDTO)cbApartments.SelectedItem).Id.Value,
                    BuidlingId = ((LookupDTO)cbBuildings.SelectedItem).Id.Value,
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
                Amount = nudAmount.Value,
                ApartmentId = ((LookupDTO)cbApartments.SelectedItem).Id.Value,
                BuidlingId = ((LookupDTO)cbBuildings.SelectedItem).Id.Value,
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

        private void nudAmount_Validating(object sender, CancelEventArgs e)
        {
            if (nudAmount.Value > 0)
            {
                e.Cancel = false;
                errorProvider1.SetError(nudAmount, string.Empty);
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(nudAmount, Messages.AmountMustBePositive);
            }
        }

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            await FillApartmentsInCombobox();
        }
    }
}
