using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.Items.Enums;
using DataAccessLayer.Repositories.MaterialIssueItem.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using DataAccessLayer.Repositories.Purchases.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.Users.Enums;
using RealEstate.Global.Controls;
using RealEstate.Global.Extensions;
using RealEstate.Global.Helpers;
using RealEstate.PurchaseInvoices;
using SmartPOS_UILayer.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RealEstate.Inventory

{
    public partial class frmMaterialIssuesManagement : frmBase
    {
        private SearchMaterialIssueItemsRequest _search = new SearchMaterialIssueItemsRequest();
        public frmMaterialIssuesManagement()
        {
            InitializeComponent();
        }

        private void frmMaterialIssuesManagement_Load(object sender, EventArgs e)
        {
            SetComboboxedToDefault();
            RefreshDateTimePickers(GetPeriod, dtpMin, dtpMax, btnRefresh, btnExportExcel);
            SearchMaterialIssues();
        }

        private void SetComboboxedToDefault()
        {
            FillBuildingsInCombobox(cbBuildings, true);
            cbApartments.DataSource = null;
        }

        private GetPeriodResponse? GetPeriod()
        {
            var period = _materialIssueItemService.GetPeriod(new GetMaterialIssueItemsPeriodRequest
            {
                SearchText = txtFilterValue.Text.Trim()
            });
            return period;
        }

        private void SearchMaterialIssues()
        {
            var items = _materialIssueItemService.SearchItems(_search);
            dgvIssuedtems.DataSource = items;
            lblCount.Text = dgvIssuedtems.Rows.Count.ToString("N0");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchMaterialIssues();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvIssuedtems);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAddMaterialIssue frm = new frmAddMaterialIssue();
            frm.ShowDialog();
            frmMaterialIssuesManagement_Load(sender, e);
        }

        private void dtpMin_ValueChanged(object sender, EventArgs e)
        {
            _search.MinDate = DateOnly.FromDateTime(dtpMin.Value);
            SearchMaterialIssues();
        }

        private void dtpMax_ValueChanged(object sender, EventArgs e)
        {
            _search.MaxDate = DateOnly.FromDateTime(dtpMax.Value);
            SearchMaterialIssues();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _search.SearchText = txtFilterValue.Text.Trim();
            SearchMaterialIssues();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvItems_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvIssuedtems.Columns.Count != 12)
                throw new Exception();

            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ItemId)].Visible = false;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.MaterialIssueId)].Visible = false;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.BuildingId)].Visible = false;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ApartmentId)].Visible = false;

            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ItemName)].HeaderText = Messages.ItemName;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.BuildingName)].HeaderText = Messages.BuildingName;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentNumber;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.UnitCost)].HeaderText = Messages.UnitCost;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.TotalCost)].HeaderText = Messages.TotalCost;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.Quantity)].HeaderText = Messages.Quantity;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.IssueDate)].HeaderText = Messages.IssueDate;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.Notes)].HeaderText = Messages.Notes;

            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.UnitCost)].Width = 110; 
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.BuildingName)].Width = 110;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ApartmentNumber)].Width = 65;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.TotalCost)].Width = 120;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ItemName)].Width = 120;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.Quantity)].Width = 90;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.BuildingId)].Width = 90;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ApartmentId)].Width = 90;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.IssueDate)].Width = 110;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.Notes)].Width = 200;

            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ItemName)].DisplayIndex = 0; 
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.BuildingName)].DisplayIndex = 1;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ApartmentNumber)].DisplayIndex = 2;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.UnitCost)].DisplayIndex = 3;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.Quantity)].DisplayIndex = 4;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.TotalCost)].DisplayIndex = 5;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.BuildingId)].DisplayIndex = 6;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.ApartmentId)].DisplayIndex = 7;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.IssueDate)].DisplayIndex = 8;
            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.Notes)].DisplayIndex = 9;

            dgvIssuedtems.Columns[nameof(MaterialIssueItemResponse.IssueDate)]
                .DefaultCellStyle.Format = GlobalFormats.DataGridViewDate;

            dgvIssuedtems.SetCountFormat(
                nameof(MaterialIssueItemResponse.Quantity),
                nameof(MaterialIssueItemResponse.UnitCost),
                nameof(MaterialIssueItemResponse.TotalCost));
        }

        private void cmsItems_Opening(object sender, CancelEventArgs e)
        {
            if (dgvIssuedtems.Rows.Count == 0 || dgvIssuedtems.CurrentRow == null)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false; 
        }

        private void cbApartments_SelectedIndexChanged(object sender, EventArgs e)
        {
            _search.ApartmentId = cbApartments.MapLookUpValue();
            SearchMaterialIssues();
        }

        private void cbBuildings_SelectedIndexChanged(object sender, EventArgs e)
        {
            long? buildingId = cbBuildings.MapLookUpValue();
            if (buildingId != null)
            {
                var apatments = _apartmentService.GetBuildingApartmentsLookUpItems(buildingId);
                cbApartments.FillLookUpItems(apatments, Messages.AllApartments);
                _search.ApartmentId = cbApartments.MapLookUpValue();
            }
            else
            {
                cbApartments.DataSource = null;
                _search.ApartmentId = null;
            }
            _search.BuildingId = buildingId;
            SearchMaterialIssues();
        }

        private void addInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddPurchaseInvoice frm = new frmAddPurchaseInvoice();
            frm.ShowDialog();
            frmMaterialIssuesManagement_Load(sender, e);
        }

        private void addItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditItem frm = new frmAddEditItem();
            frm.ShowDialog();
            frmMaterialIssuesManagement_Load(sender, e);
        }


        private void itemDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvIssuedtems.CurrentRow.Cells;
            long itemId = (long)cells[nameof(MaterialIssueItemResponse.ItemId)].Value;
            frmItemDetails frm = new frmItemDetails(itemId);
            frm.ShowDialog();
            frmMaterialIssuesManagement_Load(sender, e);
        }

        private void editItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cells = dgvIssuedtems.CurrentRow.Cells;
            long itemId = (long)cells[nameof(MaterialIssueItemResponse.ItemId)].Value;
            frmAddEditItem frm = new frmAddEditItem(itemId);
            frm.ShowDialog();
            frmMaterialIssuesManagement_Load(sender, e);
        } 
    }
}
