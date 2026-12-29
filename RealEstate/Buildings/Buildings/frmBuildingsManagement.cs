using BusinessLayer.Building;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Buildings.DTOs;
using DataAccessLayer.Repositories.Buildings.Enums;
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Controls;
using DataAccessLayer.Repositories.Users.Enums;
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
    public partial class frmBuildingsManagement : frmBase
    {
        private SearchBuildingsRequest _request = new SearchBuildingsRequest();
        public frmBuildingsManagement()
        {
            InitializeComponent();
        }

        private void frmBuildingsManagement_Load(object sender, EventArgs e)
        {
            SetDefaultComboboxValues();
            SearchBuilding();
        }

        private void SearchBuilding()
        {
            var buildings = _buildingService.SearchBuildings(_request);
            dgvBuildings.DataSource = buildings;
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvBuildings.Rows.Count.ToString("N0");


        private void SetDefaultComboboxValues()
        {
            cbStatus.FillComboBox<enActivityStatus>(Messages.AllStatuses);
            cbConstructionStatus.FillComboBox<enBuildingConstructionStatus>(Messages.AllConstructionStatuses);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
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

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _request.IsActive = cbStatus.MapActivityStatus();
            SearchBuilding();
        }

        private void cbConstructionStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _request.ConstructionStatus = cbConstructionStatus.MapEnumValue<enBuildingConstructionStatus>();
            SearchBuilding();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _request.BuildingName = txtFilterValue.Text.Trim();
            SearchBuilding();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvBuildings.Columns.Count !=10)
                throw new Exception();

            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingId)].Visible = false;

            dgvBuildings.Columns[nameof(BuildingItemResponse.Address)].HeaderText = Messages.Address;

            dgvBuildings.Columns[nameof(BuildingItemResponse.FloorsCount)].HeaderText = Messages.FloorsCount;

            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingName)].HeaderText = Messages.BuildingName;

            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingConstructionStatus)].HeaderText = Messages.ConstructionStatus;

            dgvBuildings.Columns[nameof(BuildingItemResponse.IsActive)].HeaderText = Messages.IsActive;

            dgvBuildings.Columns[nameof(BuildingItemResponse.ApartmentsCount)].HeaderText = Messages.ApartmentsCount;

            dgvBuildings.Columns[nameof(BuildingItemResponse.MaterialIssuesCount)].HeaderText = Messages.MaterialIssuesCount;

            dgvBuildings.Columns[nameof(BuildingItemResponse.ExpensesAmount)].HeaderText = Messages.ExpensesAmount;

            dgvBuildings.Columns[nameof(BuildingItemResponse.ConstructionDate)].HeaderText = Messages.ConstructionDate;


            dgvBuildings.Columns[nameof(BuildingItemResponse.FloorsCount)].Width = 80; 
            dgvBuildings.Columns[nameof(BuildingItemResponse.Address)].Width = 200; 
            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingName)].Width = 150; 
            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingConstructionStatus)].Width = 120; 
            dgvBuildings.Columns[nameof(BuildingItemResponse.IsActive)].Width = 70; 
            dgvBuildings.Columns[nameof(BuildingItemResponse.ApartmentsCount)].Width = 80; 
            dgvBuildings.Columns[nameof(BuildingItemResponse.MaterialIssuesCount)].Width = 80; 
            dgvBuildings.Columns[nameof(BuildingItemResponse.ExpensesAmount)].Width = 80; 
            dgvBuildings.Columns[nameof(BuildingItemResponse.ConstructionDate)].Width = 110;

            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingName)].DisplayIndex = 0;
            dgvBuildings.Columns[nameof(BuildingItemResponse.Address)].DisplayIndex = 1;
            dgvBuildings.Columns[nameof(BuildingItemResponse.FloorsCount)].DisplayIndex = 2;
            dgvBuildings.Columns[nameof(BuildingItemResponse.BuildingConstructionStatus)].DisplayIndex = 3;
            dgvBuildings.Columns[nameof(BuildingItemResponse.ConstructionDate)].DisplayIndex = 4;
            dgvBuildings.Columns[nameof(BuildingItemResponse.ApartmentsCount)].DisplayIndex = 5;
            dgvBuildings.Columns[nameof(BuildingItemResponse.MaterialIssuesCount)].DisplayIndex = 6;
            dgvBuildings.Columns[nameof(BuildingItemResponse.ExpensesAmount)].DisplayIndex = 7;
            dgvBuildings.Columns[nameof(BuildingItemResponse.IsActive)].DisplayIndex = 8;

            dgvBuildings.SetCountFormat(
                nameof(BuildingItemResponse.ApartmentsCount),
                nameof(BuildingItemResponse.MaterialIssuesCount),
                nameof(BuildingItemResponse.ExpensesAmount),
                nameof(BuildingItemResponse.FloorsCount));

            dgvBuildings.Columns[nameof(BuildingItemResponse.ConstructionDate)].DefaultCellStyle.Format
            = Global.Helpers.GlobalFormats.DataGridViewDate;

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

        private void changeBuildingStatusToolStripMenuItem_Click(object sender, EventArgs e)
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

            var response = _buildingService.ChangeActivityStatusById(buildingId);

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

            SearchBuilding();
        }

        private void deleteBuildingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvBuildings.CurrentRow.Cells;
            long buildingId = (long)cells[nameof(BuildingItemResponse.BuildingId)].Value;
            if (MessageBox.Show(
                Messages.ConfirmDeleteUserText,
                Messages.ConfirmDeleteCaption,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _buildingService.DeleteById(buildingId,Session.User.UserId);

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

            SearchBuilding();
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
            deleteBuildingToolStripMenuItem.Enabled = Session.User.UserType == enUserType.Admin;
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvBuildings.CurrentRow.Cells;
            long buildingId = (long)cells[nameof(BuildingItemResponse.BuildingId)].Value;
            frmBuildingDetails frm = new frmBuildingDetails(buildingId);
            frm.ShowDialog();
        }

        private void addApartmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvBuildings.CurrentRow.Cells;
            long buildingId = (long)cells[nameof(BuildingItemResponse.BuildingId)].Value;
            frmAddEditApartment frm = new frmAddEditApartment();
            frm.ShowDialog();
            frmBuildingsManagement_Load(sender, e);
        }
    }
}
