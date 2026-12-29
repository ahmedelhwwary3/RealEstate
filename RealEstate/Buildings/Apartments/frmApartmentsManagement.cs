using BusinessLayer.Apartment;
using BusinessLayer.Building;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Apartments.Enum;
using DataAccessLayer.Repositories.Buildings.DTOs;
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

namespace RealEstate.Buildings
{
    public partial class frmApartmentsManagement : frmBase
    {  
        SearchApartmentsRequest _request = new SearchApartmentsRequest();
        public frmApartmentsManagement()
        {
            InitializeComponent(); 
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmApartmentsManagement_Load(object sender, EventArgs e)
        { 
            SetDefaultComboboxValues();
            SearchApartments();
        }

        private void SetDefaultComboboxValues()
        { 
            cbApartmentConstructionStatus.FillComboBox<enApartmentConstructionStatus>(Messages.AllConstructionStatuses);
            cbFinishingTypes.FillComboBox<enFinishingType>(Messages.AllFinishingTypes);
            cbBlockStatus.FillComboBox<enBlockStatus>(Messages.AllBlockStatuses);
            cbIsActive.FillComboBox<enActivityStatus>(Messages.AllStatuses);
            var buildings = _buildingService.GetBuildingsLookUp();
            cbBuildings.FillLookUpItems(buildings, Messages.AllBuildings);
            cbBuildings.Enabled = buildings.Count > 0; 
        }

        private void SearchApartments()
        { 
            var apartments = _apartmentService.SearchApartments(_request);
            dgvApartments.DataSource = apartments;
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvApartments.Rows.Count.ToString("N0");

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvApartments);
        }

        private void btnAddApartment_Click(object sender, EventArgs e)
        {
            frmAddEditApartment frm = new frmAddEditApartment();
            frm.ShowDialog();
            frmApartmentsManagement_Load(sender, e);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmApartmentsManagement_Load(null, null);
        }


        private void addApartmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddApartment.PerformClick();
        }

        private void editApartmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvApartments.CurrentRow.Cells;
            long apartmentId = (long)cells[nameof(ApartmentItemResponse.ApartmentId)].Value;
            frmAddEditApartment frm = new frmAddEditApartment(apartmentId);
            frm.ShowDialog();
            frmApartmentsManagement_Load(sender, e);
        }

        private void changeApartmentStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvApartments.CurrentRow.Cells;
            long apartmentId = (long)cells[nameof(ApartmentItemResponse.ApartmentId)].Value;
            bool isActive = (bool)cells[nameof(SearchUsersItemResponse.IsActive)].Value;
            if (MessageBox.Show(
                 isActive ? Messages.ConfirmDeactivateApartmentText : Messages.ConfirmActivateApartmentText,
                 isActive ? Messages.ConfirmDeactivateCaption : Messages.ConfirmActivateCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _apartmentService.ChangeActivityStatusById(apartmentId);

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

            SearchApartments();
        }

        private void deleteApartmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvApartments.CurrentRow.Cells;
            long apartmentId = (long)cells[nameof(ApartmentItemResponse.ApartmentId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeleteUserText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _apartmentService.DeleteById(apartmentId,Session.User.UserId);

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
            SearchApartments();
        }

        private void dgvApartments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvApartments.Columns.Count != 13)
                throw new Exception();

            dgvApartments.Columns[nameof(ApartmentItemResponse.BuildingId)].Visible = false;
            dgvApartments.Columns[nameof(ApartmentItemResponse.ApartmentId)].Visible = false;

            dgvApartments.Columns[nameof(ApartmentItemResponse.BuildingName)].HeaderText = Messages.BuildingName;

            dgvApartments.Columns[nameof(ApartmentItemResponse.FloorNumber)].HeaderText = Messages.FloorNumber;

            dgvApartments.Columns[nameof(ApartmentItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;

            dgvApartments.Columns[nameof(ApartmentItemResponse.Area)].HeaderText = Messages.Area;

            dgvApartments.Columns[nameof(ApartmentItemResponse.RoomsCount)].HeaderText = Messages.RoomsCount;

            dgvApartments.Columns[nameof(ApartmentItemResponse.BathroomsCount)].HeaderText = Messages.BathroomsCount;

            dgvApartments.Columns[nameof(ApartmentItemResponse.ApartmentFinishingType)].HeaderText = Messages.FinishingType;

            dgvApartments.Columns[nameof(ApartmentItemResponse.ApartmentConstructionStatus)].HeaderText = Messages.ConstructionStatus;

            dgvApartments.Columns[nameof(ApartmentItemResponse.ApartmentBlockStatus)].HeaderText = Messages.BlockStatus; 

            dgvApartments.Columns[nameof(ApartmentItemResponse.IsActive)].HeaderText = Messages.IsActive;

            dgvApartments.Columns[nameof(ApartmentItemResponse.CreatedAt)].HeaderText = Messages.CreatedAt;


            dgvApartments.Columns[nameof(ApartmentItemResponse.BuildingName)].Width = 110;

            dgvApartments.Columns[nameof(ApartmentItemResponse.FloorNumber)].Width = 80;

            dgvApartments.Columns[nameof(ApartmentItemResponse.ApartmentNumber)].Width = 100;

            dgvApartments.Columns[nameof(ApartmentItemResponse.Area)].Width = 80;

            dgvApartments.Columns[nameof(ApartmentItemResponse.RoomsCount)].Width = 80;

            dgvApartments.Columns[nameof(ApartmentItemResponse.BathroomsCount)].Width = 80;

            dgvApartments.Columns[nameof(ApartmentItemResponse.ApartmentFinishingType)].Width = 100;

            dgvApartments.Columns[nameof(ApartmentItemResponse.ApartmentConstructionStatus)].Width = 130;

            dgvApartments.Columns[nameof(ApartmentItemResponse.ApartmentBlockStatus)].Width = 100; 

            dgvApartments.Columns[nameof(ApartmentItemResponse.IsActive)].Width = 70;

            dgvApartments.Columns[nameof(ApartmentItemResponse.CreatedAt)].Width = 110;


            dgvApartments.SetCountFormat(
                nameof(ApartmentItemResponse.RoomsCount),
                nameof(ApartmentItemResponse.BathroomsCount),
                nameof(ApartmentItemResponse.Area));

            dgvApartments.Columns[nameof(ApartmentItemResponse.CreatedAt)].DefaultCellStyle.Format
                = Global.Helpers.GlobalFormats.DataGridViewDate;

            dgvApartments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void dgvApartments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvApartments.SetEnumFormatting(e);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        { 
            _request.Search = txtFilterValue.Text.Trim();
            SearchApartments();
        }

        private void cbApartmentConstructionStatus_SelectedIndexChanged(object sender, EventArgs e)
        { 
            _request.ApartmentConstructionStatus = cbApartmentConstructionStatus.MapEnumValue<enApartmentConstructionStatus>();
            SearchApartments();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            _request.IsActive = cbIsActive.MapActivityStatus();
            SearchApartments();
        }


        private void cbBlockStatus_SelectedIndexChanged(object sender, EventArgs e)
        { 
            _request.BlockStatus = cbBlockStatus.MapEnumValue<enBlockStatus>();
            SearchApartments();
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        { 
            _request.BuildingId = cbBuildings.MapLookUpValue();
            SearchApartments();
        }

        private void cmsApartments_Opening(object sender, CancelEventArgs e)
        {
            if (dgvApartments.CurrentRow == null || dgvApartments.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            var cells = dgvApartments.CurrentRow.Cells;
            bool isActive = (bool)cells[nameof(ApartmentItemResponse.IsActive)].Value;
            changeApartmentStatusToolStripMenuItem.Text = isActive ? Messages.Deactivate : Messages.Activate;
        }

        private void cbFinishingTypes_SelectedIndexChanged(object sender, EventArgs e)
        { 
            _request.FinishingType = cbFinishingTypes.MapEnumValue<enFinishingType>();
            SearchApartments();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvApartments.CurrentRow.Cells;
            long apartmentId = (long)cells[nameof(ApartmentItemResponse.ApartmentId)].Value;
            frmApartmentDetails frm = new frmApartmentDetails(apartmentId);
            frm.ShowDialog();
            frmApartmentsManagement_Load(sender, e);
        }
    }
}
