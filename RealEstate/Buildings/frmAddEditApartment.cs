using BusinessLayer.Apartment;
using BusinessLayer.Building;
using BusinessLayer.Helpers;
using ClosedXML.Excel;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Buildings.DTOs;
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
    public partial class frmAddEditApartment : frmBase
    {
        private enFormMode _mode;
        private readonly IApartmentService _apartmentService;
        private readonly IBuildingService _buildingService;
        private long _apartmentId;
        public frmAddEditApartment()
        {
            InitializeComponent();
            _buildingService
            = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            _apartmentService
           = Program.ServiceProvider.GetRequiredService<IApartmentService>();
            _mode = enFormMode.Add; 
            if (_apartmentService == null || _buildingService == null)
                return;
        }

        public frmAddEditApartment(long apartmentId)
        {
            InitializeComponent();
            _mode = enFormMode.Edit;
            _apartmentId = apartmentId;
            _buildingService
           = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            _apartmentService
           = Program.ServiceProvider.GetRequiredService<IApartmentService>();
            if (_apartmentService == null || _buildingService == null)
                return;
        }

        private async void frmAddEditApartment_Load(object sender, EventArgs e)
        {
            await SetDefaultValues();
            if (_mode == enFormMode.Edit)
            {
                await LoadData();
            }
        }

        private async Task LoadData()
        {
            var apartment = await _apartmentService.GetApartmentByIdAsync(_apartmentId);
            if (apartment == null)
            {
                MessageBox.Show(
                    Messages.ApartmentNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            cbBuildings.Enabled = false;
            txtApartmentNumber.Text = apartment.ApartmentNumber;
            nudArea.Value = apartment.Area;
            chkIsActive.Checked = apartment.IsActive;
            cbBuildings.SelectedValue = apartment.BuildingId;
            cbConstructionStatus.SelectedIndex = cbConstructionStatus.FindString(apartment.ConstructionStatus.GetDisplayName());
            cbFinishingType.SelectedIndex = cbFinishingType.FindString(apartment.FinishingType.GetDisplayName());
            nudArea.Value = apartment.Area;
            nudBathroomsCount.Value = apartment.BathroomCounts;
            nudFloorNumber.Value = apartment.FloorNumber;
            nudRoomsCount.Value = apartment.RoomsCount;
            txtNotes.Text = apartment.Notes;
        }
        private async Task SetDefaultValues()
        {
            nudArea.Minimum = 50;
            nudArea.Maximum = 500;
            nudArea.Value = 100;
            nudArea.Increment = 5;
            nudArea.DecimalPlaces = 2;
            nudFloorNumber.Minimum = 0;
            nudFloorNumber.Maximum = 100;
            nudFloorNumber.Value = 1;
            nudFloorNumber.Increment = 1;
            nudBathroomsCount.Minimum = 1;
            nudBathroomsCount.Maximum = 5;
            nudBathroomsCount.Value = 1;
            nudBathroomsCount.Increment = 1;
            nudRoomsCount.Minimum = 1;
            nudRoomsCount.Maximum = 20;
            nudRoomsCount.Value = 2;
            nudRoomsCount.Increment = 1;

            SetTitle();
            chkIsActive.Checked = true;
            txtApartmentNumber.Clear();
            txtNotes.Clear();

            var buildings = await _buildingService.GetBuildingsLookUpAsync();
            cbBuildings.FillLookUpItems(buildings);
            cbBuildings.Enabled = buildings.Count > 0;
            cbConstructionStatus.FillWithApartmentConstructionStatuses();
            cbFinishingType.FillWithFinishingTypes();
        }

        private void SetTitle()
        {
            lblTitle.Text = _mode == enFormMode.Add ?
                Messages.AddApartment : Messages.EditApartment;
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
                var addRequest = new AddApartmentRequest
                {
                    ApartmentNumber = txtApartmentNumber.Text.Trim(),
                    IsActive = chkIsActive.Checked,
                    BuildingId = (long)((LookupDTO)cbBuildings.SelectedItem).Id.Value,
                    ConstructionStatus = cbConstructionStatus.MapApartmentConstructionStatus().Value,
                    Area = nudArea.Value,
                    FinishingType = cbFinishingType.MapFinishingType().Value,
                    BathroomCounts = Convert.ToByte(nudBathroomsCount.Value),
                    RoomsCount = Convert.ToByte(nudRoomsCount.Value),
                    FloorNumber = Convert.ToByte(nudFloorNumber.Value),
                    Notes = txtNotes.Text.Trim(),
                    UserId = Session.User.UserId
                };
                var addResponse = await _apartmentService.AddAsync(addRequest);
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
                _apartmentId = addResponse.Id;
                _mode = enFormMode.Edit;
                frmAddEditApartment_Load(null, null);
                return;
            }

            var editRequest = new UpdateApartmentRequest
            {
                ApartmentId = _apartmentId,
                ApartmentNumber = txtApartmentNumber.Text.Trim(),
                IsActive = chkIsActive.Checked,
                ConstructionStatus = cbConstructionStatus.MapApartmentConstructionStatus().Value,
                Area = nudArea.Value,
                FinishingType = cbFinishingType.MapFinishingType().Value,
                BathroomCounts = Convert.ToByte(nudBathroomsCount.Value),
                RoomsCount = Convert.ToByte(nudRoomsCount.Value),
                FloorNumber = Convert.ToByte(nudFloorNumber.Value),
                Notes = txtNotes.Text.Trim(),
                UserId = Session.User.UserId
            };
            var editResponse = await _apartmentService.UpdateAsync(editRequest);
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
            frmAddEditApartment_Load(null, null);
            return;
        }

        private void txtApartmentNumber_Validating(object sender, CancelEventArgs e)
        {
            long buildingId = ((LookupDTO)cbBuildings.SelectedItem).Id.Value;
            var response = _apartmentService.IsUniqueByApartmentNumber(
                txtApartmentNumber.Text.Trim(), buildingId, _apartmentId);
            if (response.IsSuccess)
            {
                e.Cancel = false;
                errorProvider1.SetError(txtApartmentNumber, string.Empty);
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txtApartmentNumber, response.Message);
            }
        }
    }
}
