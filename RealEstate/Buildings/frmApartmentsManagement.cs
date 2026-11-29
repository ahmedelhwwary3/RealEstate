using BusinessLayer.Apartment;
using BusinessLayer.Building;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstate.Buildings
{
    public partial class frmApartmentsManagement : frmBase
    {
        private readonly IApartmentService _apartmentService;
        private readonly IBuildingService _buildingService;
        private bool _isLoading = true;
        SearchApartmentsRequest _request = new SearchApartmentsRequest();
        public frmApartmentsManagement()
        {
            InitializeComponent();
            _buildingService
            = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            _apartmentService
            = Program.ServiceProvider.GetRequiredService<IApartmentService>();
            if (_apartmentService == null || _buildingService == null)
                return;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void frmApartmentsManagement_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            await SetDefaultComboboxValues();
            await SearchApartmentsAsync();
            _isLoading = false;
        }

        private async Task SetDefaultComboboxValues()
        {
            cbApartmentConstructionStatus.FillWithApartmentConstructionStatuses(Messages.AllConstructionStatuses);
            cbFinishingTypes.FillWithFinishingTypes(Messages.AllFinishingTypes);
            cbBlockStatus.FillWithBlockStatuses(Messages.AllBlockStatuses);
            cbIsActive.FillWithActivityStatuses();
            var buildings = await _buildingService.GetBuildingsLookUpAsync();
            cbBuildings.FillLookUpItems(buildings, Messages.AllBuildings);
            cbBuildings.Enabled = buildings.Count > 0;
        }

        private async Task SearchApartmentsAsync()
        {
            var apartments = await _apartmentService.SearchApartmentsAsync(_request);
            dgvApartments.DataSource = apartments;
            RefreshCountAsync();
        }

        private void RefreshCountAsync() => lblCount.Text = dgvApartments.Rows.Count.ToString("N0");

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvApartments);
        }

        private void btnAddApartment_Click(object sender, EventArgs e)
        {
            frmAddEditApartment frm = new frmAddEditApartment();
            frm.ShowDialog();
            btnRefresh.PerformClick();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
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
            btnRefresh.PerformClick();
        }

        private async void changeApartmentStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvApartments.CurrentRow.Cells;
            long apartmentId = (long)cells[nameof(ApartmentItemResponse.ApartmentId)].Value;
            bool isActive = (bool)cells[nameof(SearchUsersResponse.IsActive)].Value;
            if (MessageBox.Show(
                 isActive ? Messages.ConfirmDeactivateApartmentText : Messages.ConfirmActivateApartmentText,
                 isActive ? Messages.ConfirmDeactivateCaption : Messages.ConfirmActivateCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = await _apartmentService.ChangeActivityStatusByIdAsync(apartmentId);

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

            await SearchApartmentsAsync();
        }

        private async void deleteApartmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvApartments.CurrentRow.Cells;
            long apartmentId = (long)cells[nameof(ApartmentItemResponse.ApartmentId)].Value;

            if (MessageBox.Show(
                 Messages.ConfirmDeleteUserText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = await _apartmentService.DeleteByIdAsync(apartmentId);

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
            await SearchApartmentsAsync();
        }

        private void dgvApartments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvApartments.Columns.Count != 14)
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

            dgvApartments.Columns[nameof(ApartmentItemResponse.BlockReason)].HeaderText = Messages.BlockReason;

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

            dgvApartments.Columns[nameof(ApartmentItemResponse.BlockReason)].Width = 110;

            dgvApartments.Columns[nameof(ApartmentItemResponse.IsActive)].Width = 70;

            dgvApartments.Columns[nameof(ApartmentItemResponse.CreatedAt)].Width = 80;


            dgvApartments.SetCountFormat(
                nameof(ApartmentItemResponse.RoomsCount),
                nameof(ApartmentItemResponse.BathroomsCount),
                nameof(ApartmentItemResponse.Area));

            dgvApartments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void dgvApartments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvApartments.FormatEnumCells(e);
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _request.Search = txtFilterValue.Text.Trim();
            await SearchApartmentsAsync();
        }

        private async void cbApartmentConstructionStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _request.ApartmentConstructionStatus = cbApartmentConstructionStatus.MapApartmentConstructionStatus();
            await SearchApartmentsAsync();
        }

        private async void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _request.IsActive = cbIsActive.MapActivityStatus();
            await SearchApartmentsAsync();
        }


        private async void cbBlockStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _request.BlockStatus = cbBlockStatus.MapBlockStatus();
            await SearchApartmentsAsync();
        }

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _request.BuildingId = (long?)((LookupDTO)cbBuildings.SelectedItem).Id;
            await SearchApartmentsAsync();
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

        private async void cbFinishingTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _request.FinishingType = cbFinishingTypes.MapFinishingType();
            await SearchApartmentsAsync();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvApartments.CurrentRow.Cells;
            long apartmentId = (long)cells[nameof(ApartmentItemResponse.ApartmentId)].Value;
            frmApartmentDetails frm = new frmApartmentDetails(apartmentId);
            frm.ShowDialog();
            btnRefresh.PerformClick( );
        }
    }
}
