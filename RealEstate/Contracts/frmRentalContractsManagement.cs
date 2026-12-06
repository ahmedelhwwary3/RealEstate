using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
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

namespace RealEstate.Contracts
{
    public partial class frmRentalContractsManagement : frmBase
    {
        private bool _isLoading = true;
        private SearchRentalInstallmentsRequest _searchRequest = new SearchRentalInstallmentsRequest();
        public frmRentalContractsManagement()
        {
            InitializeComponent();
        }

        private async void frmRentalContractsManagement_Load(object sender, EventArgs e)
        {
            await SetComboboxesToDefault();
            await SearchRentalContractsAsync();
        }

        private async Task SetComboboxesToDefault()
        {
            _isLoading = true;
            await FillBuildingsInCombobox(cbBuildings);
            cbContractStatus.FillComboBox<enRentalContractStatus>(Messages.AllRentalContractStatuses);
            _isLoading = false;
        } 

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await SearchRentalContractsAsync();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvRentalContracts);
        }

        private async void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            await SearchRentalContractsAsync();
        }

        private async Task SearchRentalContractsAsync()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            var contracts = await _rentalContractService.SearchRentalContractsAsync(_searchRequest);
            dgvRentalContracts.DataSource = contracts;
            RefreshCount();
            _isLoading = false;
        }

        private void RefreshCount() => lblCount.Text = dgvRentalContracts.Rows.Count.ToString("N0");

        private async void cbContractStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.ContractStatus = cbContractStatus.MapEnumValue<enRentalContractStatus>();
            await SearchRentalContractsAsync();
        }

        private async void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.BuildingId = cbBuildings.MapLookUpValue();
            await SearchRentalContractsAsync();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvRentalContracts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvRentalContracts.SetEnumFormatting(e);
        }

        private void dgvRentalContracts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvRentalContracts.Columns.Count != 13)
                throw new Exception();
             
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.BuildingId)].Visible = false;

            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.PersonId)].HeaderText = Messages.PersonId;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.RentalContractId)].HeaderText = Messages.RentalContractId;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.PersonName)].HeaderText = Messages.CustomerName;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.StartDate)].HeaderText = Messages.StartDate;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.EndDate)].HeaderText = Messages.EndDate;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.SecurityDepositAgreed)].HeaderText = Messages.SecurityDeposit;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.RentAmount)].HeaderText = Messages.RentAmount;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.MonthlyInstallmentsCount)].HeaderText = Messages.MonthlyInstallmentsCount; 
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.TotalPaidAmount)].HeaderText = Messages.PaidAmount;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.RentalContractStatus)].HeaderText = Messages.ContractStatus;

            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.RentalContractId)].DisplayIndex = 0;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.PersonId)].DisplayIndex = 1;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.PersonName)].DisplayIndex = 2;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.ApartmentNumber)].DisplayIndex = 3;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.BuildingName)].DisplayIndex = 4;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.MonthlyInstallmentsCount)].DisplayIndex = 5;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.StartDate)].DisplayIndex = 6;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.EndDate)].DisplayIndex = 7;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.RentAmount)].DisplayIndex = 8;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.TotalPaidAmount)].DisplayIndex = 9;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.SecurityDepositAgreed)].DisplayIndex =10;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.RentalContractStatus)].DisplayIndex = 11;

            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.PersonName)].Width = 150;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.RentalContractStatus)].Width = 85;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.RentalContractId)].Width = 70;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.PersonId)].Width = 70;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.BuildingName)].Width = 120;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.ApartmentNumber)].Width = 90;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.StartDate)].Width = 100;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.EndDate)].Width = 100;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.SecurityDepositAgreed)].Width = 80;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.RentAmount)].Width = 80;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.MonthlyInstallmentsCount)].Width = 80;
            dgvRentalContracts.Columns[nameof(RentalContractItemResponse.TotalPaidAmount)].Width = 90;

            dgvRentalContracts.SetCountFormat(
                nameof(RentalContractItemResponse.BuildingId),
                nameof(RentalContractItemResponse.PersonId),
                nameof(RentalContractItemResponse.RentalContractId),
                nameof(RentalContractItemResponse.MonthlyInstallmentsCount),
                nameof(RentalContractItemResponse.SecurityDepositAgreed),
                nameof(RentalContractItemResponse.RentAmount),
                nameof(RentalContractItemResponse.TotalPaidAmount));

            dgvRentalContracts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }
    }
}
