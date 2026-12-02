using BusinessLayer.Building;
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
    public partial class frmBuildingsManagement : frmBase
    {
        private bool _isLoading = true;
        private readonly IBuildingService _buildingService;
        private SearchBuildingsRequest _request = new SearchBuildingsRequest();
        public frmBuildingsManagement()
        {
            InitializeComponent();
            _buildingService
           = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            if (_buildingService == null)
                return;
        }

        private async void frmBuildingsManagement_Load(object sender, EventArgs e)
        { 
            SetDefaultComboboxValues();
            await SearchBuildingAsync(); 
        }

        private async Task SearchBuildingAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var buildings = await _buildingService.SearchBuildingsAsync(_request);
            dgvBuildings.DataSource = buildings;
            RefreshCount();
            _isLoading = false;
        }

        private void RefreshCount() => lblCount.Text = dgvBuildings.Rows.Count.ToString("N0");


        private void SetDefaultComboboxValues()
        {
            _isLoading = true;
            cbStatus.FillWithActivityStatuses(Messages.AllStatuses);
            cbConstructionStatus.FillWithBuildingConstructionStatuses(Messages.AllConstructionStatuses);
            _isLoading = false;
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            frmBuildingsManagement_Load(null, null);
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            frmAddEditBuilding frm = new frmAddEditBuilding();
            frm.ShowDialog();
            frmBuildingsManagement_Load(sender, e);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvBuildings);
        }

        private async void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        { 
            _request.IsActive = cbStatus.MapActivityStatus();
            await SearchBuildingAsync();
        }

        private async void cbConstructionStatus_SelectedIndexChanged(object sender, EventArgs e)
        { 
            _request.ConstructionStatus = cbConstructionStatus.MapBuildingConstructionStatus();
            await SearchBuildingAsync();
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        { 
            _request.BuildingName = txtFilterValue.Text.Trim();
            await SearchBuildingAsync(); 
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvBuildings.Columns.Count != 9)
                throw new Exception();

            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingId)].Visible = false;

            dgvBuildings.Columns[nameof(BuildingItemResponse.Address)].HeaderText = Messages.Address;

            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingName)].HeaderText = Messages.BuildingName;

            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingConstructionStatus)].HeaderText = Messages.ConstructionStatus;

            dgvBuildings.Columns[nameof(BuildingItemResponse.IsActive)].HeaderText = Messages.IsActive;

            dgvBuildings.Columns[nameof(BuildingItemResponse.ApartmentsCount)].HeaderText = Messages.ApartmentsCount;

            dgvBuildings.Columns[nameof(BuildingItemResponse.MaterialIssuesCount)].HeaderText = Messages.MaterialIssuesCount;

            dgvBuildings.Columns[nameof(BuildingItemResponse.ExpensesAmount)].HeaderText = Messages.ExpensesAmount;

            dgvBuildings.Columns[nameof(BuildingItemResponse.ConstructionDate)].HeaderText = Messages.ConstructionDate;


            dgvBuildings.Columns[nameof(BuildingItemResponse.Address)].Width = 200;

            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingName)].Width = 150;

            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingConstructionStatus)].Width = 120;

            dgvBuildings.Columns[nameof(BuildingItemResponse.IsActive)].Width = 70;

            dgvBuildings.Columns[nameof(BuildingItemResponse.ApartmentsCount)].Width = 100;

            dgvBuildings.Columns[nameof(BuildingItemResponse.MaterialIssuesCount)].Width = 130;

            dgvBuildings.Columns[nameof(BuildingItemResponse.ExpensesAmount)].Width = 130;

            dgvBuildings.Columns[nameof(BuildingItemResponse.ConstructionDate)].Width = 110;

            dgvBuildings.SetCountFormat(
                nameof(BuildingItemResponse.ApartmentsCount),
                nameof(BuildingItemResponse.MaterialIssuesCount),
                nameof(BuildingItemResponse.ExpensesAmount));


            dgvBuildings.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void dgvBuildings_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvBuildings.SetEnumFormatting(e);
        }

        private void addBuildingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddExpense.PerformClick();
        }

        private void editBuildingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cell = dgvBuildings.CurrentRow.Cells;
            long buildingId = (long)cell[nameof(BuildingItemResponse.BuildingId)].Value;
            frmAddEditBuilding frm = new frmAddEditBuilding(buildingId);
            frm.ShowDialog();
            frmBuildingsManagement_Load(sender, e);
        }

        private async void changeBuildingStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvBuildings.CurrentRow.Cells;
            long buildingId = (long)cells[nameof(BuildingItemResponse.BuildingId)].Value;
            bool isActive = (bool)cells[nameof(SearchUsersItemResponse.IsActive)].Value;
            if (MessageBox.Show(
                 isActive ? Messages.ConfirmDeactivateBuildingText : Messages.ConfirmActivateBuildingText,
                 isActive ? Messages.ConfirmDeactivateCaption : Messages.ConfirmActivateCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = await _buildingService.ChangeActivityStatusByIdAsync(buildingId);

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

            await SearchBuildingAsync();
        }

        private async void deleteBuildingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvBuildings.CurrentRow.Cells;
            long buildingId = (long)cells[nameof(BuildingItemResponse.BuildingId)].Value;
            if (MessageBox.Show(
                Messages.ConfirmDeleteUserText,
                Messages.ConfirmDeleteCaption,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = await _buildingService.DeleteByIdAsync(buildingId);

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

            await SearchBuildingAsync();
        }

        private void cmsBuildings_Opening(object sender, CancelEventArgs e)
        {
            if (dgvBuildings.CurrentRow == null || dgvBuildings.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
            var cells = dgvBuildings.CurrentRow.Cells;
            bool isActive = (bool)cells[nameof(BuildingItemResponse.IsActive)].Value;
            changeStatusToolStripMenuItem.Text = isActive ? Messages.Deactivate : Messages.Activate;
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvBuildings.CurrentRow.Cells;
            long buildingId = (long)cells[nameof(BuildingItemResponse.BuildingId)].Value;
            frmBuildingDetails frm = new frmBuildingDetails(buildingId); 
            frm.ShowDialog();
        }
    }
}
