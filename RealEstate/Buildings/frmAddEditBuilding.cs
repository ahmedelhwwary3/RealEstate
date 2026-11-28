using BusinessLayer.Apartment;
using BusinessLayer.Building;
using BusinessLayer.Expense;
using BusinessLayer.Helpers;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Buildings.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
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

namespace RealEstate.Buildings
{
    public partial class frmAddEditBuilding : frmBase
    {
        private enFormMode _mode;
        private readonly IBuildingService _buildingService;
        private long _buildingId;
        public frmAddEditBuilding()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
            _buildingService = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            if (_buildingService == null)
                return;
        }

        public frmAddEditBuilding(long buildingId)
        {
            InitializeComponent();
            _buildingId = buildingId;
            _mode = enFormMode.Edit;
            _buildingService = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            if (_buildingService == null)
                return;
        }

        private async void frmAddEditBuilding_Load(object sender, EventArgs e)
        {
            await SetDefaultValues();
            if (_mode == enFormMode.Edit)
            {
                await LoadData();
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            if (_mode == enFormMode.Add)
            {
                var addRequest = new AddBuildingRequest
                {
                    Address = txtAddress.Text.Trim(),
                    IsActive = chkIsActive.Checked,
                    BuildingName = txtBuildingName.Text.Trim(),
                    ConstructionDate = DateOnly.FromDateTime(dtpConstructinDate.Value),
                    ConstructionStatus = (enBuildingConstructionStatus)((KeyValuePair<int, string>)cbConstructionStatus.SelectedItem).Key,
                    Notes = txtNotes.Text.Trim(),
                    UserId = Session.User.UserId
                };
                var addResponse = await _buildingService.AddAsync(addRequest);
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
                _buildingId = addResponse.Id;
                _mode = enFormMode.Edit;
                frmAddEditBuilding_Load(null, null);
                return;
            }

            var editRequest = new UpdateBuildingRequest
            {
                BuildingId = _buildingId,
                Address = txtAddress.Text.Trim(),
                IsActive = chkIsActive.Checked,
                BuildingName = txtBuildingName.Text.Trim(),
                ConstructionDate = DateOnly.FromDateTime(dtpConstructinDate.Value),
                ConstructionStatus = (enBuildingConstructionStatus)((KeyValuePair<int, string>)cbConstructionStatus.SelectedItem).Key,
                Notes = txtNotes.Text.Trim(),
                UserId = Session.User.UserId
            };
            var editResponse = await _buildingService.UpdateAsync(editRequest);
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
            frmAddEditBuilding_Load(null, null);
            return;
        }

        private async Task LoadData()
        {
            var building = await _buildingService.GetBuildingByIdAsync(_buildingId);
            if (building == null)
            {
                MessageBox.Show(
                    Messages.BuildingNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            txtBuildingName.Text = building.BuildingName;
            txtNotes.Text = building?.Notes;
            txtAddress.Text = building.Address;
            chkIsActive.Checked = building.IsActive;
            dtpConstructinDate.Value = building.ConstructionDate.ToDateTime(TimeOnly.MinValue);
            cbConstructionStatus.SelectedIndex = cbConstructionStatus.FindString(building.ConstructionStatus.GetDisplayName());
        }

        private async Task SetDefaultValues()
        {
            string? startDate = Program.Configuration.GetSection("Application").GetSection("StartDate").Value;
            if (string.IsNullOrEmpty(startDate))
                throw new Exception("Application StartDate not found in appsettings.json");

            dtpConstructinDate.MinDate = Convert.ToDateTime(startDate);
            dtpConstructinDate.Value = DateTime.UtcNow;
            dtpConstructinDate.MaxDate = DateTimePicker.MaximumDateTime;

            txtBuildingName.Clear();
            SetTitle();
            cbConstructionStatus.FillWithBuildingConstructionStatuses(Messages.AllConstructionStatuses);
            chkIsActive.Checked = true;
        }

        private void SetTitle()
        {
            lblTitle.Text = _mode == enFormMode.Add ?
                Messages.AddBuilding : Messages.EditBuilding;
        }

        private void txtBuildingName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtBuildingName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtBuildingName, Messages.RequiredField);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtBuildingName, string.Empty);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtAddress_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAddress.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAddress, Messages.RequiredField);
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAddress, string.Empty);
            }
        }

        private void llAddApartment_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditApartment frm = new frmAddEditApartment();
            frm.ShowDialog();
        }
    }
}
