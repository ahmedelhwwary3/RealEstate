using BusinessLayer.Apartment;
using BusinessLayer.Building;
using BusinessLayer.Helpers;
using ClosedXML.Excel;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Apartments.Enum;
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
using System.Windows.Forms;

namespace RealEstate.Buildings
{
    public partial class frmAddEditApartment : frmBase
    {
        private enFormMode _mode;
        private long? _apartmentId=null;
        public frmAddEditApartment()
        {
            InitializeComponent();
            _mode = enFormMode.Add;
        }

        public frmAddEditApartment(long apartmentId)
        {
            InitializeComponent();
            _mode = enFormMode.Edit;
            _apartmentId = apartmentId;
        }

        private void frmAddEditApartment_Load(object sender, EventArgs e)
        {
            SetDefaultValues();
            if (_mode == enFormMode.Edit)
            {
                LoadData();
            }
        }

        private void LoadData()
        {
            var apartment = _apartmentService.GetApartmentById(_apartmentId.Value);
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
            txtArea.Text = apartment.Area.ToString("N0");
            chkIsActive.Checked = apartment.IsActive;
            cbBuildings.SelectedValue = apartment.BuildingId;
            cbConstructionStatus.SelectedIndex = cbConstructionStatus.FindString(apartment.ConstructionStatus.GetDisplayName());
            cbFinishingType.SelectedIndex = cbFinishingType.FindString(apartment.FinishingType.GetDisplayName());
            nudBathroomsCount.Value = apartment.BathroomCounts;
            nudFloorNumber.Value = apartment.FloorNumber;
            nudRoomsCount.Value = apartment.RoomsCount;
            txtNotes.Text = apartment.Notes;
        }
        private void SetDefaultValues()
        {
            txtArea.Clear();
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

            FillBuildingsInCombobox(cbBuildings,false);
            btnSave.Enabled = cbBuildings.Items.Count > 0;
            cbConstructionStatus.FillComboBox<enApartmentConstructionStatus>();
            cbFinishingType.FillComboBox<enFinishingType>();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
                return;

            if (_mode == enFormMode.Add)
            {
                var addRequest = new AddApartmentRequest
                {
                    ApartmentNumber = txtApartmentNumber.Text.Trim(),
                    IsActive = chkIsActive.Checked,
                    BuildingId = cbBuildings.MapLookUpValue().Value,
                    ConstructionStatus = cbConstructionStatus.MapEnumValue<enApartmentConstructionStatus>().Value,
                    Area = Convert.ToInt64(txtArea.Text.Trim()),
                    FinishingType = cbFinishingType.MapEnumValue<enFinishingType>().Value,
                    BathroomCounts = Convert.ToByte(nudBathroomsCount.Value),
                    RoomsCount = Convert.ToByte(nudRoomsCount.Value),
                    FloorNumber = Convert.ToByte(nudFloorNumber.Value),
                    Notes = txtNotes.Text.Trim(),
                    UserId = Session.User.UserId
                };
                var addResponse = _apartmentService.Add(addRequest);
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
                ApartmentId = _apartmentId.Value,
                ApartmentNumber = txtApartmentNumber.Text.Trim(),
                IsActive = chkIsActive.Checked,
                ConstructionStatus = cbConstructionStatus.MapEnumValue<enApartmentConstructionStatus>().Value,
                Area = Convert.ToInt64(txtArea.Text.Trim()),
                FinishingType = cbFinishingType.MapEnumValue<enFinishingType>().Value,
                BathroomCounts = Convert.ToByte(nudBathroomsCount.Value),
                RoomsCount = Convert.ToByte(nudRoomsCount.Value),
                FloorNumber = Convert.ToByte(nudFloorNumber.Value),
                Notes = txtNotes.Text.Trim(),
                UserId = Session.User.UserId
            };
            var editResponse = _apartmentService.Update(editRequest);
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
            if ( string.IsNullOrEmpty(txtApartmentNumber.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtApartmentNumber, Messages.RequiredField);
                return;
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtApartmentNumber, string.Empty);
            }

            long buildingId = cbBuildings.MapLookUpValue().Value;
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

        private void txtArea_Validating(object sender, CancelEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtArea.Text.Trim()) && Convert.ToInt64(txtArea.Text.Trim()) > 0)
            {
                e.Cancel = false;
                errorProvider1.SetError(txtArea, string.Empty);
            }
            else
            {
                e.Cancel = true;
                errorProvider1.SetError(txtArea, Messages.AmountMustBePositive);
            }
        }

        private void txtArea_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar);
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            long? buildingId = cbBuildings.MapLookUpValue();
            if (buildingId == null)
                return;

            byte? floors = _buildingService.GetFloorsCount(buildingId.Value);
            nudFloorNumber.Maximum = floors.Value;
        }
    }
}
