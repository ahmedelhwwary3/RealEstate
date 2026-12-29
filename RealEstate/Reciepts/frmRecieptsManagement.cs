using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using DataAccessLayer.Repositories.User.DTOs;
using RealEstate.Buildings;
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

namespace RealEstate.Reciepts
{
    public partial class frmRecieptsManagement : frmBase
    {
        private long _contractId;
        private SearchRecieptRequest _search = new SearchRecieptRequest();
        public frmRecieptsManagement(long contractId)
        {
            InitializeComponent();
            _contractId = contractId;
        }

        public frmRecieptsManagement()
        {
            InitializeComponent();
        }

        private void frmRecieptsManagement_Load(object sender, EventArgs e)
        {
            SetComboboxesAsDefault();
            SearchReciepts();
        }

        private void SearchReciepts()
        {
            var reciepts = _receiptAllocationService.SearchReceipts(_search);
            dgvReciepts.DataSource = reciepts;
            RefreshCount();
        }

        private void RefreshCount()
        {
            lblCount.Text = dgvReciepts.Rows.Count.ToString("N0");
        }

        private void SetComboboxesAsDefault()
        {
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            FillBuildingsInCombobox(cbBuildings);
            cbRecieptType.FillComboBox<enReceiptAllocationType>(Messages.AllRecieptTypes);
        }

        private GetPeriodResponse GetPeriod()
        {
            var period = _receiptAllocationService.GetPeriod(new GetReceiptAllocationPeriodRequest
            {
                SearchText = txtFilterValue.Text.Trim(),
                RecieptAllocationType = cbRecieptType.MapEnumValue<enReceiptAllocationType>(),
                BuildingId = cbBuildings.MapLookUpValue()
            });
            return period;
        }

        private void btnAddNewReciept_Click(object sender, EventArgs e)
        {
            frmAddReceipt frm = new frmAddReceipt();
            frm.ShowDialog();
            frmRecieptsManagement_Load(sender, e);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchReciepts();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _search.SearchText = txtFilterValue.Text.Trim();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchReciepts();
        }

        private void cbRecieptType_SelectedIndexChanged(object sender, EventArgs e)
        {
            _search.RecieptAllocationType = cbRecieptType.MapEnumValue<enReceiptAllocationType>();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchReciepts();
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            _search.BuildingId = cbBuildings.MapLookUpValue();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchReciepts();
        }

        private void dgvReciepts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dgvReciepts.SetEnumFormatting(e);
        }

        private void dgvReciepts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvReciepts.Columns.Count != 11)
                throw new Exception();

            dgvReciepts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dgvReciepts.Columns[nameof(RecieptItemResponse.BuildingId)].Visible = false;
            dgvReciepts.Columns[nameof(RecieptItemResponse.ApartmentId)].Visible = false;

            dgvReciepts.Columns[nameof(RecieptItemResponse.AllocationType)].HeaderText = Messages.AllocationType;
            dgvReciepts.Columns[nameof(RecieptItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;
            dgvReciepts.Columns[nameof(RecieptItemResponse.Amount)].HeaderText = Messages.Amount;
            dgvReciepts.Columns[nameof(RecieptItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvReciepts.Columns[nameof(RecieptItemResponse.FullName)].HeaderText = Messages.FullName;
            dgvReciepts.Columns[nameof(RecieptItemResponse.ReceiptDate)].HeaderText = Messages.RecieptDate;
            dgvReciepts.Columns[nameof(RecieptItemResponse.ReceiptNumber)].HeaderText = Messages.ReceiptNumber;
            dgvReciepts.Columns[nameof(RecieptItemResponse.PersonId)].HeaderText = Messages.PersonId;
            dgvReciepts.Columns[nameof(RecieptItemResponse.ReceiptAllocationId)].HeaderText = Messages.ReceiptAllocationId;

            // Column Widths
            dgvReciepts.Columns[nameof(RecieptItemResponse.AllocationType)].Width = 100;
            dgvReciepts.Columns[nameof(RecieptItemResponse.Amount)].Width = 90;
            dgvReciepts.Columns[nameof(RecieptItemResponse.BuildingName)].Width = 90;
            dgvReciepts.Columns[nameof(RecieptItemResponse.FullName)].Width = 120;
            dgvReciepts.Columns[nameof(RecieptItemResponse.ReceiptDate)].Width = 100;
            dgvReciepts.Columns[nameof(RecieptItemResponse.ReceiptNumber)].Width = 120;
            dgvReciepts.Columns[nameof(RecieptItemResponse.PersonId)].Width = 70;
            dgvReciepts.Columns[nameof(RecieptItemResponse.ReceiptAllocationId)].Width = 70;

            //dgvReciepts.Columns[nameof(RecieptItemResponse.ReceiptDate)].f
            dgvReciepts.SetCountFormat(
                nameof(RecieptItemResponse.Amount),
                nameof(RecieptItemResponse.PersonId),
                nameof(RecieptItemResponse.ReceiptAllocationId));

            // Date Format
            dgvReciepts.Columns[nameof(RecieptItemResponse.ReceiptDate)]
                .DefaultCellStyle.Format = GlobalFormats.DataGridViewDate;
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvReciepts);
        }

        private void apartmentDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvReciepts.CurrentRow.Cells;
            long apartmentId = Convert.ToInt64(cells[nameof(RecieptItemResponse.ApartmentId)].Value);
            frmApartmentDetails frm = new frmApartmentDetails(apartmentId);
            frm.ShowDialog();
            frmRecieptsManagement_Load(sender, e);
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddNewReciept.PerformClick();
        }

        private void cmsSaleContracts_Opening(object sender, CancelEventArgs e)
        {
            if (dgvReciepts.Rows.Count == 0 || dgvReciepts.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false;
        }

        private void detailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvReciepts.CurrentRow.Cells;
            long receiptAllocationId = Convert.ToInt64(cells[nameof(RecieptItemResponse.ReceiptAllocationId)].Value);
            frmReceiptDetails frm = new frmReceiptDetails(receiptAllocationId);
            frm.ShowDialog();
        }

        private void dtpMin_ValueChanged(object sender, EventArgs e)
        {
            _search.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            SearchReciepts();
        }

        private void dtpMax_ValueChanged(object sender, EventArgs e)
        {
            _search.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            SearchReciepts();
        }
         
    }
}
