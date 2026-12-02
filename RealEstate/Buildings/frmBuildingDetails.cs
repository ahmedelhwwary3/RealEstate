using BusinessLayer.Building;
using BusinessLayer.Helpers;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Buildings.DTOs;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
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
    public partial class frmBuildingDetails : frmBase
    {
        private readonly IBuildingService _buildingService;
        private long _buildingId;
        public frmBuildingDetails(long buildingId)
        {
            InitializeComponent();
            _buildingService = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            _buildingId = buildingId;
            if (_buildingService == null)
                return;
        }

        private async void frmBuildingDetails_Load(object sender, EventArgs e)
        {
            var details = await _buildingService.GetDetailsAsync(_buildingId);
            if (details == null)
            {
                MessageBox.Show(
                    Messages.BuildingNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            LoadData(details);
        }

        private void LoadData(GetBuildingDetailsResponse details)
        {
            lblBuildingAddress.Text = details.Address;
            lblNotes.Text = details.Notes;
            lblConstructionDate.Text = details.ConstructionDate.ToString();
            lblConstructionStatus.Text = details.ConstructionStatus.GetDisplayName();
            lblFloorsCount.Text = details.FloorsCount.ToString("N0");
            lblBuildingName.Text = details.BuildingName;
            lblIsActive.Text = details.IsActive ? Messages.Active : Messages.Inactive;
            lblMaterialIssuesCount.Text = details.MaterialIssuesCount.ToString("N0");
            lblExpensesAmount.Text = details.TotalExpenses.ToString("N0");

            dgvApartments.DataSource = details.Apartments;
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvApartments.Rows.Count.ToString("N0");

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmBuildingDetails_Load(null, null);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvApartments);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvContracts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvApartments.SetEnumFormatting(e);
        }

        private void dgvApartments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvApartments.Columns.Count != 10)
                throw new Exception();

            dgvApartments.Columns[nameof(BuildingApartementItemResponse.ApartmentId)].Visible = false;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.Area)].HeaderText = Messages.Area;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.IsActive)].HeaderText = Messages.IsActive;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.BathroomsCount)].HeaderText = Messages.BathroomsCount;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.BlockReason)].HeaderText = Messages.BlockReason;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.BlockStatus)].HeaderText = Messages.BlockStatus;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.ConstructionStatus)].HeaderText = Messages.ConstructionStatus;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.RoomsCount)].HeaderText = Messages.RoomsCount;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.FinishingType)].HeaderText = Messages.FinishingType;

            dgvApartments.Columns[nameof(BuildingApartementItemResponse.ApartmentNumber)].Width = 80;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.Area)].Width = 80;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.IsActive)].Width = 60;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.BathroomsCount)].Width = 80;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.BlockReason)].Width = 110;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.BlockStatus)].Width = 100;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.ConstructionStatus)].Width = 110;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.RoomsCount)].Width = 80;
            dgvApartments.Columns[nameof(BuildingApartementItemResponse.FinishingType)].Width = 110;

            dgvApartments.SetDecimalFormat(
                nameof(BuildingApartementItemResponse.Area));

            dgvApartments.SetCountFormat(
               nameof(BuildingApartementItemResponse.BathroomsCount),
                  nameof(BuildingApartementItemResponse.RoomsCount));


            dgvApartments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvApartments.CurrentRow.Cells;
            var apartmentId = (long)cells[nameof(BuildingApartementItemResponse.ApartmentId)].Value;
            frmApartmentDetails frm= new frmApartmentDetails(apartmentId);
            frm.ShowDialog();
        }
    }
}
