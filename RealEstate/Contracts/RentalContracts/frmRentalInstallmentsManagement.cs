using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.Reciepts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstate.Contracts.RentalContracts
{
    public partial class frmRentalInstallmentsManagement : frmBase
    {
        private SearchRentalInstallmentsInPeriodRequest _searchRequest = new SearchRentalInstallmentsInPeriodRequest();
        public frmRentalInstallmentsManagement()
        {
            InitializeComponent();
        }

        private void frmRentalInstallmentsManagement_Load(object sender, EventArgs e)
        {
            SetComboboxesToDefault();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInstallments();
        }

        private void SetComboboxesToDefault()
        {
            FillBuildingsInCombobox(cbBuildings, true);
            cbPaymentStatus.FillComboBox<enInstallmentPaymentStatus>(Messages.AllPaymentStatuses);
        }

        private void SearchInstallments()
        {
            var installments = _rentalInstallmentService.SearchInstallmentsInPeriod(_searchRequest);
            dgvInstallments.DataSource = installments;
            RefreshCount();
        }

        private void RefreshCount() => lblCount.Text = dgvInstallments.Rows.Count.ToString("N0");

        private GetPeriodResponse? GetPeriod()
        {
            var period = _rentalInstallmentService.GetPeriod(new GetRentalInstallmentPeriodRequest
            {
                BuildingId = cbBuildings.MapLookUpValue(),
                SearchText = txtFilterValue.Text.Trim(),
                PaymentStatus = cbPaymentStatus.MapEnumValue<enInstallmentPaymentStatus>()
            });
            return period;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchInstallments();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvInstallments);
        }

        private void dtpMin_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            SearchInstallments();
        }

        private void dtpMax_ValueChanged(object sender, EventArgs e)
        {
            _searchRequest.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            SearchInstallments();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _searchRequest.SearchText = txtFilterValue.Text.Trim();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInstallments();
        }

        private void cbPaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.InstallmentStatus = cbPaymentStatus.MapEnumValue<enInstallmentPaymentStatus>();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInstallments();
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _searchRequest.BuildingId = cbBuildings.MapLookUpValue();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchInstallments();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSaleInstallments_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvInstallments.Columns.Count != 15)
                throw new Exception();

            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.RentalInstallmentId)].Visible = false;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.BuildingId)].Visible = false;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.ApartmentId)].Visible = false;

            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.RentalContractId)].HeaderText = Messages.RentalContractId;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonId)].HeaderText = Messages.PersonId;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.InstallmentNumber)].HeaderText = Messages.InstallmentNumber;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodStartDate)].HeaderText = Messages.PeriodStartDate;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodEndDate)].HeaderText = Messages.PeriodEndDate;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.DueDate)].HeaderText = Messages.DueDate;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.Amount)].HeaderText = Messages.Amount;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.RemainingAmount)].HeaderText = Messages.RemainingAmount;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PaidAmount)].HeaderText = Messages.PaidAmount;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PayingStatus)].HeaderText = Messages.PaymentStatus;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonName)].HeaderText = Messages.CustomerName;

            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.InstallmentNumber)].Width = 90;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.RentalContractId)].Width = 60;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonId)].Width = 60;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodStartDate)].Width = 90;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodEndDate)].Width = 90;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.DueDate)].Width = 90;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.Amount)].Width = 90;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PaidAmount)].Width = 90;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.RemainingAmount)].Width = 90;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PayingStatus)].Width = 115;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.BuildingName)].Width = 115;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonName)].Width = 115;

            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.RentalContractId)].DisplayIndex = 0;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonId)].DisplayIndex = 1;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PersonName)].DisplayIndex = 2;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.BuildingName)].DisplayIndex = 3;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.InstallmentNumber)].DisplayIndex = 4;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.DueDate)].DisplayIndex = 5;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodStartDate)].DisplayIndex = 6;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodEndDate)].DisplayIndex = 7;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.Amount)].DisplayIndex = 8;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PaidAmount)].DisplayIndex = 9;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.RemainingAmount)].DisplayIndex = 10;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PayingStatus)].DisplayIndex = 11;

            dgvInstallments.SetCountFormat(
                nameof(RentalInstallmentInPeriodItemResponse.InstallmentNumber),
                nameof(RentalInstallmentInPeriodItemResponse.Amount),
                nameof(RentalInstallmentInPeriodItemResponse.PersonId),
                nameof(RentalInstallmentInPeriodItemResponse.PaidAmount),
                nameof(RentalInstallmentInPeriodItemResponse.RemainingAmount));

            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.DueDate)]
                .DefaultCellStyle.Format = GlobalFormats.DataGridViewDate;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodEndDate)]
             .DefaultCellStyle.Format = GlobalFormats.DataGridViewDate;
            dgvInstallments.Columns[nameof(RentalInstallmentInPeriodItemResponse.PeriodStartDate)]
             .DefaultCellStyle.Format = GlobalFormats.DataGridViewDate;

            dgvInstallments.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;
        }

        private void dgvSaleInstallments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvInstallments.SetEnumFormatting(e);
        }

        private void addReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            long personId = Convert.ToInt64(dgvInstallments.CurrentRow.Cells[nameof(RentalInstallmentInPeriodItemResponse.PersonId)].Value);
            long apartmentId = Convert.ToInt64(dgvInstallments.CurrentRow.Cells[nameof(RentalInstallmentInPeriodItemResponse.ApartmentId)].Value);
            long buildingId = Convert.ToInt64(dgvInstallments.CurrentRow.Cells[nameof(RentalInstallmentInPeriodItemResponse.BuildingId)].Value);
            frmAddReceipt frm = new frmAddReceipt(buildingId, apartmentId, personId);
            frm.ShowDialog();
            frmRentalInstallmentsManagement_Load(sender, e);
        }

        private void cmsSaleContracts_Opening(object sender, CancelEventArgs e)
        {
            if (dgvInstallments.Rows.Count == 0 || dgvInstallments.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }
            e.Cancel = false; 
            var status = (enInstallmentPaymentStatus)dgvInstallments.CurrentRow.Cells[nameof(RentalInstallmentInPeriodItemResponse.PayingStatus)].Value;
            addReceiptToolStripMenuItem.Enabled = (status == enInstallmentPaymentStatus.Overdue || status == enInstallmentPaymentStatus.PartiallyPaidOverdue);
        }
    }
}
