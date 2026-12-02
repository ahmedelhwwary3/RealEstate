using BusinessLayer.Apartment;
using BusinessLayer.Helpers;
using DataAccessLayer.Enums;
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
    public partial class frmApartmentDetails : frmBase
    {
        private readonly IApartmentService _apartmentService;
        private long _apartmentId;
        private long _buildingId;
        public frmApartmentDetails(long apartmentId)
        {
            InitializeComponent();
            _apartmentService
            = Program.ServiceProvider.GetRequiredService<IApartmentService>();
            _apartmentId = apartmentId;
            if (_apartmentService == null)
                return;
        }

        private async void frmApartmentDetails_Load(object sender, EventArgs e)
        {
            var details = await _apartmentService.GetDetailsAsync(_apartmentId);
            if (details == null)
            {
                MessageBox.Show(
                    Messages.ApartmentNotFoundText,
                    Messages.NotFoundCaption,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            LoadData(details);
        }

        private void LoadData(GetDetailsResponse details)
        {
            lblApartmentNumber.Text = details.ApartmentNumber;
            lblArea.Text = details.Area.ToString("N0");
            lblbathroomsCount.Text = details.BathroomsCount.ToString("N0");
            lblBlockReason.Text = details.BlockReason;
            lblBlockStatus.Text = details.BlockStatus.GetDisplayName();
            lblBuildingName.Text = details.BuildingName;
            lblConstructionStatus.Text = details.ConstructionStatus.GetDisplayName();
            lblIsActive.Text = details.IsActive ? Messages.Active : Messages.Inactive;
            lblFinishingType.Text = details.FinishingType.GetDisplayName();
            lblRoomsCount.Text = details.RoomsCount.ToString("N0");

            _buildingId = details.BuildingId;
            dgvContracts.DataSource = details.Contracts;
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvContracts.Rows.Count.ToString("N0");

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmApartmentDetails_Load(null, null);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvContracts);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llBuilding_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        { 
            frmBuildingDetails frm = new frmBuildingDetails(_buildingId);
            frm.ShowDialog();
            frmApartmentDetails_Load(sender, e);
        }

        private void dgvContracts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvContracts.Columns.Count != 5)
                throw new Exception();

            dgvContracts.Columns[nameof(ApartmentContractItemResponse.ContractId)].Visible = false;

            dgvContracts.Columns[nameof(ApartmentContractItemResponse.ContractAmount)].HeaderText = Messages.Amount;
            dgvContracts.Columns[nameof(ApartmentContractItemResponse.ContractDate)].HeaderText = Messages.ContractDate;
            dgvContracts.Columns[nameof(ApartmentContractItemResponse.Notes)].HeaderText = Messages.Notes;
            dgvContracts.Columns[nameof(ApartmentContractItemResponse.ContractType)].HeaderText = Messages.ContractType;


            dgvContracts.Columns[nameof(ApartmentContractItemResponse.ContractAmount)].Width = 120;
            dgvContracts.Columns[nameof(ApartmentContractItemResponse.ContractDate)].Width = 100;
            dgvContracts.Columns[nameof(ApartmentContractItemResponse.Notes)].Width = 200;
            dgvContracts.Columns[nameof(ApartmentContractItemResponse.ContractType)].Width = 110;

            dgvContracts.SetCountFormat(
                nameof(ApartmentContractItemResponse.ContractAmount));


            dgvContracts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void dgvContracts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvContracts.SetEnumFormatting(e);
        }
    }
}
