using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using DataAccessLayer.Repositories.Users.Enums;
using RealEstate.Contracts.RentalContracts;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.Reciepts;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using static RealEstate.Contracts.RentalContracts.ctrlRentalContractActions;

namespace RealEstate.Contracts
{
    public partial class frmRentalContractsManagement : frmBase
    {
        private SearchRentalInstallmentsRequest _searchRequest = new SearchRentalInstallmentsRequest();
        public frmRentalContractsManagement()
        {
            InitializeComponent();
        }

        private void frmRentalContractsManagement_Load(object sender, EventArgs e)
        {
            SetComboboxesToDefault();
            SearchRentalContracts();
        }

        private void SetComboboxesToDefault()
        {
            FillBuildingsInCombobox(cbBuildings, true);
            cbContractStatus.FillComboBox<enRentalContractStatus>(Messages.AllRentalContractStatuses);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchRentalContracts();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvContracts);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            SearchRentalContracts();
        }

        private void SearchRentalContracts()
        {
            var contracts = _rentalContractService.SearchRentalContracts(_searchRequest);
            dgvContracts.DataSource = contracts;
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvContracts.Rows.Count.ToString("N0");

        private void cbContractStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.ContractStatus = cbContractStatus.MapEnumValue<enRentalContractStatus>();
            SearchRentalContracts();
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.BuildingId = cbBuildings.MapLookUpValue();
            SearchRentalContracts();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvRentalContracts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvContracts.SetEnumFormatting(e);
        }

        private void dgvRentalContracts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvContracts.Columns.Count != 14)
                throw new Exception();

            dgvContracts.Columns[nameof(RentalContractItemResponse.BuildingId)].Visible = false;
            dgvContracts.Columns[nameof(RentalContractItemResponse.ApartmentId)].Visible = false;

            dgvContracts.Columns[nameof(RentalContractItemResponse.PersonId)].HeaderText = Messages.PersonId;
            dgvContracts.Columns[nameof(RentalContractItemResponse.RentalContractId)].HeaderText = Messages.RentalContractId;
            dgvContracts.Columns[nameof(RentalContractItemResponse.PersonName)].HeaderText = Messages.CustomerName;
            dgvContracts.Columns[nameof(RentalContractItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvContracts.Columns[nameof(RentalContractItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;
            dgvContracts.Columns[nameof(RentalContractItemResponse.StartDate)].HeaderText = Messages.StartDate;
            dgvContracts.Columns[nameof(RentalContractItemResponse.EndDate)].HeaderText = Messages.EndDate;
            dgvContracts.Columns[nameof(RentalContractItemResponse.SecurityDepositAgreed)].HeaderText = Messages.SecurityDeposit;
            dgvContracts.Columns[nameof(RentalContractItemResponse.RentAmount)].HeaderText = Messages.RentAmount;
            dgvContracts.Columns[nameof(RentalContractItemResponse.MonthlyInstallmentsCount)].HeaderText = Messages.MonthlyInstallmentsCount;
            dgvContracts.Columns[nameof(RentalContractItemResponse.TotalPaidAmount)].HeaderText = Messages.PaidAmount;
            dgvContracts.Columns[nameof(RentalContractItemResponse.RentalContractStatus)].HeaderText = Messages.ContractStatus;

            dgvContracts.Columns[nameof(RentalContractItemResponse.RentalContractId)].DisplayIndex = 0;
            dgvContracts.Columns[nameof(RentalContractItemResponse.PersonId)].DisplayIndex = 1;
            dgvContracts.Columns[nameof(RentalContractItemResponse.PersonName)].DisplayIndex = 2;
            dgvContracts.Columns[nameof(RentalContractItemResponse.ApartmentNumber)].DisplayIndex = 3;
            dgvContracts.Columns[nameof(RentalContractItemResponse.BuildingName)].DisplayIndex = 4;
            dgvContracts.Columns[nameof(RentalContractItemResponse.MonthlyInstallmentsCount)].DisplayIndex = 5;
            dgvContracts.Columns[nameof(RentalContractItemResponse.StartDate)].DisplayIndex = 6;
            dgvContracts.Columns[nameof(RentalContractItemResponse.EndDate)].DisplayIndex = 7;
            dgvContracts.Columns[nameof(RentalContractItemResponse.RentAmount)].DisplayIndex = 8;
            dgvContracts.Columns[nameof(RentalContractItemResponse.TotalPaidAmount)].DisplayIndex = 9;
            dgvContracts.Columns[nameof(RentalContractItemResponse.SecurityDepositAgreed)].DisplayIndex = 10;
            dgvContracts.Columns[nameof(RentalContractItemResponse.RentalContractStatus)].DisplayIndex = 11;

            dgvContracts.Columns[nameof(RentalContractItemResponse.PersonName)].Width = 150;
            dgvContracts.Columns[nameof(RentalContractItemResponse.RentalContractStatus)].Width = 85;
            dgvContracts.Columns[nameof(RentalContractItemResponse.RentalContractId)].Width = 70;
            dgvContracts.Columns[nameof(RentalContractItemResponse.PersonId)].Width = 70;
            dgvContracts.Columns[nameof(RentalContractItemResponse.BuildingName)].Width = 120;
            dgvContracts.Columns[nameof(RentalContractItemResponse.ApartmentNumber)].Width = 90;
            dgvContracts.Columns[nameof(RentalContractItemResponse.StartDate)].Width = 100;
            dgvContracts.Columns[nameof(RentalContractItemResponse.EndDate)].Width = 100;
            dgvContracts.Columns[nameof(RentalContractItemResponse.SecurityDepositAgreed)].Width = 80;
            dgvContracts.Columns[nameof(RentalContractItemResponse.RentAmount)].Width = 80;
            dgvContracts.Columns[nameof(RentalContractItemResponse.MonthlyInstallmentsCount)].Width = 80;
            dgvContracts.Columns[nameof(RentalContractItemResponse.TotalPaidAmount)].Width = 90;

            dgvContracts.SetCountFormat(
                nameof(RentalContractItemResponse.BuildingId),
                nameof(RentalContractItemResponse.PersonId),
                nameof(RentalContractItemResponse.RentalContractId),
                nameof(RentalContractItemResponse.MonthlyInstallmentsCount),
                nameof(RentalContractItemResponse.SecurityDepositAgreed),
                nameof(RentalContractItemResponse.RentAmount),
                nameof(RentalContractItemResponse.TotalPaidAmount));

            dgvContracts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void btnAddRentalContract_Click(object sender, EventArgs e)
        {
            frmAddEditRentalContract frm = new frmAddEditRentalContract();
            frm.ShowDialog();
            frmRentalContractsManagement_Load(sender, e);
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddRentalContract.PerformClick();
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvContracts.CurrentRow.Cells;
            long contractId = Convert.ToInt64(cells[nameof(RentalContractItemResponse.RentalContractId)].Value);
            long apartmentId = Convert.ToInt64(cells[nameof(RentalContractItemResponse.ApartmentId)].Value);
            long buildingId = Convert.ToInt64(cells[nameof(RentalContractItemResponse.BuildingId)].Value);
            frmRentalContractDetails frm = new frmRentalContractDetails(contractId, apartmentId, buildingId);
            frm.ShowDialog();
            frmRentalContractsManagement_Load(sender, e);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long contractId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.RentalContractId)].Value);
            long personId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.PersonId)].Value);
            frmAddEditRentalContract frm = new frmAddEditRentalContract(contractId, personId);
            frm.ShowDialog();
            frmRentalContractsManagement_Load(sender, e);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long contractId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.RentalContractId)].Value);
            if (MessageBox.Show(
                 Messages.ConfirmDeleteRentalContractText,
                 Messages.ConfirmDeleteCaption,
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var response = _rentalContractService.DeleteWithRecieptsAndInstalllments(contractId, Session.User.UserId);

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

            frmRentalContractsManagement_Load(sender, e);
        }

        private void cmsSaleContracts_Opening(object sender, CancelEventArgs e)
        {
            if (dgvContracts.CurrentRow == null || dgvContracts.Rows.Count == 0)
            {
                e.Cancel = true;
                return;
            }
            long contractId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.RentalContractId)].Value);
            decimal totalPaidAmount = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.TotalPaidAmount)].Value);
            decimal monthlyInstallmentsCount = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.MonthlyInstallmentsCount)].Value);
            decimal rentAmount = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.RentAmount)].Value);
            decimal securityDepositAgreed = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.SecurityDepositAgreed)].Value);

            var status = _rentalContractService.GetContractStatus(contractId);
            bool isAdmin = Session.User.UserType == enUserType.Admin; 
            bool fullyPaid = totalPaidAmount >= securityDepositAgreed + monthlyInstallmentsCount * rentAmount;
            bool readyForDeliver = status == enRentalContractStatus.Upcoming &&
                totalPaidAmount >= securityDepositAgreed;

            editToolStripMenuItem.Enabled = isAdmin;
            deleteToolStripMenuItem.Enabled = isAdmin;
            terminateToolStripMenuItem.Enabled = isAdmin && status == enRentalContractStatus.Active && !fullyPaid; 

            returnToolStripMenuItem.Enabled = status == enRentalContractStatus.Terminated ||
                status == enRentalContractStatus.Active || status == enRentalContractStatus.Expired;

            deliverToolStripMenuItem.Enabled = readyForDeliver;

            settleDepositToolStripMenuItem.Enabled = status == enRentalContractStatus.Returned;

            changeStatusToolStripMenuItem.Enabled = status != enRentalContractStatus.DepositSettled;

            addReceiptToolStripMenuItem.Enabled = !(status == enRentalContractStatus.Upcoming && readyForDeliver) && 
                !(status == enRentalContractStatus.DepositSettled) && !fullyPaid;
        }

        private void changeStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long contractId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.RentalContractId)].Value);
            long apartmentId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.ApartmentId)].Value);
            long personId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.PersonId)].Value);
            long buildingId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.BuildingId)].Value);
            var item = sender as ToolStripMenuItem;
            enAction action = item.Name switch
            {
                nameof(terminateToolStripMenuItem) => enAction.Terminate,
                nameof(deliverToolStripMenuItem) => enAction.Deliver,
                nameof(returnToolStripMenuItem) => enAction.Return,
                _ => enAction.DepositSettlement
            };
            frmChangeRentalContractStatus frm = new frmChangeRentalContractStatus(action, contractId, apartmentId, buildingId, personId);
            frm.ShowDialog();
            frmRentalContractsManagement_Load(sender, e);
        }

        private void addReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long personId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.PersonId)].Value);
            long apartmentId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.ApartmentId)].Value);
            long buildingId = Convert.ToInt64(dgvContracts.CurrentRow.Cells[nameof(RentalContractItemResponse.BuildingId)].Value);
            frmAddReceipt frm = new frmAddReceipt(buildingId, apartmentId, personId);
            frm.ShowDialog();
            frmRentalContractsManagement_Load(sender, e);
        }
    }
}
