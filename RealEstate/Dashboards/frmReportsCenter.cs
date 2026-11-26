using Azure;
using Azure.Core;
using BusinessLayer.Building;
using BusinessLayer.Report;
using ClosedXML.Excel;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.Reports.DTOs;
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

namespace RealEstate.Dashboards
{
    public partial class frmReportsCenter : frmBase
    {
        private bool _isReportAvailable;
        private bool _isLoading = true;
        private readonly IBuildingService _buildingService;
        private readonly IReportService _reportService;
        private enReportTypeFilter _reportType = enReportTypeFilter.BuildingProfitability;
        public frmReportsCenter()
        {
            InitializeComponent();
            _buildingService = Program.ServiceProvider.GetRequiredService<IBuildingService>();
            _reportService = Program.ServiceProvider.GetRequiredService<IReportService>();
            if (_buildingService == null || _reportService == null)
                return;
        }

        private async void frmReportsCenter_Load(object sender, EventArgs e)
        {
            _isLoading = true;
            FillReportTypesInCombobox();
            await FillBuildingsInCombobox();
            await RefreshDateTimePickersAsync();
            _isLoading = false;
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            if (dtpEnd.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show(
                      Messages.InvalidDateRangeText,
                      Messages.InvalidDateRangeCaption,
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Error);
                return;
            }

            btnRefresh.Enabled = false;
            var request = new GetReportRequest
            {
                BuildingId = ((LookupDTO)cbBuildings.SelectedItem).Id,
                StartDate = dtpStart.Value,
                EndDate = dtpEnd.Value
            };
            var reportType = (enReportTypeFilter)cbReportType.SelectedValue;
            switch (reportType)
            {
                case enReportTypeFilter.ApartmentStatus:
                    {
                        _reportType = enReportTypeFilter.ApartmentStatus;
                        var report = await _reportService.GetApartmentStatusReportAsync(request);
                        dgvReport.DataSource = report;
                        break;
                    }
                case enReportTypeFilter.BuildingProfitability:
                    {
                        _reportType = enReportTypeFilter.BuildingProfitability;
                        var report = await _reportService.GetBuildingProfitabilityReportAsync(request);
                        dgvReport.DataSource = report;
                        break;
                    }
                case enReportTypeFilter.ItemMovement:
                    {
                        _reportType = enReportTypeFilter.ItemMovement;
                        var report = await _reportService.GetItemMovementReportAsync(request);
                        dgvReport.DataSource = report;
                        break;
                    }
                case enReportTypeFilter.PurchaseInvoiceBalances:
                    {
                        _reportType = enReportTypeFilter.PurchaseInvoiceBalances;
                        var report = await _reportService.GetPurchaseInvoiceBalancesReportAsync(request);
                        dgvReport.DataSource = report;
                        break;
                    }

                case enReportTypeFilter.RentalInstallmentBalances:
                    {
                        _reportType = enReportTypeFilter.RentalInstallmentBalances;
                        var report = await _reportService.GetRentalInstallmentBalancesReportAsync(request);
                        dgvReport.DataSource = report;
                        break;
                    }

                default:
                    {
                        _reportType = enReportTypeFilter.SalesContractBalances;
                        var report = await _reportService.GetSalesContractBalancesReportAsync(request);
                        dgvReport.DataSource = report;
                        break;
                    }
            }
        }

        private async Task RefreshDateTimePickersAsync()
        {
            var period = await GetPeriodAsync();
            _isReportAvailable = period.MinDate.HasValue && period.MaxDate.HasValue;
            dtpStart.Enabled = _isReportAvailable;
            dtpEnd.Enabled = _isReportAvailable;
            btnRefresh.Enabled = _isReportAvailable;
            btnExportExcel.Enabled = _isReportAvailable;
            if (_isReportAvailable)
            {
                dtpEnd.MinDate = DateTimePicker.MinimumDateTime;
                dtpEnd.MaxDate = DateTimePicker.MaximumDateTime;
                dtpStart.MinDate = DateTimePicker.MinimumDateTime;
                dtpStart.MaxDate = DateTimePicker.MaximumDateTime;

                dtpStart.MaxDate = period.MaxDate.Value;
                dtpEnd.MaxDate = period.MaxDate.Value;

                dtpStart.MinDate = period.MinDate.Value;
                dtpEnd.MinDate = period.MinDate.Value;

                dtpEnd.Value = period.MaxDate.Value;
                dtpStart.Value = period.MinDate.Value;
            }
        }


        private async Task<GetReportPeriodResponse> GetPeriodAsync()
        {
            var period = await _reportService.GetReportPeriodAsync(new GetReportPeriodRequest
            {
                BuildingId = ((LookupDTO)cbBuildings.SelectedItem).Id,
                ReportType = (enReportTypeFilter)cbReportType.SelectedValue
            });
            return period;
        }
        private void FillReportTypesInCombobox()
        {
            cbReportType.DataSource = new[]
             {
             new { Value = enReportTypeFilter.BuildingProfitability, Text = "تقرير ربحية المباني" },
             new { Value = enReportTypeFilter.ApartmentStatus, Text = "تقرير حالة الشقق" },
             new { Value = enReportTypeFilter.ItemMovement, Text = "تقرير الأصناف" },
             new { Value = enReportTypeFilter.SalesContractBalances, Text = "تقرير أرصدة عقود البيع" },
             new { Value = enReportTypeFilter.RentalInstallmentBalances, Text = "تقرير أرصدة أقساط الإيجار" },
             new { Value = enReportTypeFilter.PurchaseInvoiceBalances, Text = "تقرير أرصدة فواتير الشراء" }
             };

            cbReportType.DisplayMember = "Text";
            cbReportType.ValueMember = "Value";
            cbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cbReportType.SelectedIndex = (int)enReportTypeFilter.BuildingProfitability;
        }

        private async Task FillBuildingsInCombobox()
        {
            var buildings = await _buildingService.GetBuildingsLookUpAsync();
            cbBuildings.FillLookUpItems(buildings);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void cbFilters_SelectedValueChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            await RefreshDateTimePickersAsync();
        }

        private void dgvReport_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            switch (_reportType)
            {
                case enReportTypeFilter.ApartmentStatus:
                    {
                        if (dgvReport.Columns.Count != 13)
                            throw new Exception();

                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.ApartmentId)].Visible = false;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BuildingId)].Visible = false;

                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BuildingName)].HeaderText = Messages.ApartmentStatusReportBuildingNameText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.FloorNumber)].HeaderText = Messages.ApartmentStatusReportFloorNumberText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.ApartmentNumber)].HeaderText = Messages.ApartmentStatusReportApartmentNumberText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BlockStatus)].HeaderText = Messages.ApartmentStatusReportBlockStatusText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.ConstructionStatus)].HeaderText = Messages.ApartmentStatusReportConstructionStatusText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.IsActive)].HeaderText = Messages.ApartmentStatusReportIsActiveText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.Area)].HeaderText = Messages.ApartmentStatusReportAreaText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.RoomsCount)].HeaderText = Messages.ApartmentStatusReportRoomsCountText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BathroomsCount)].HeaderText = Messages.ApartmentStatusReportBathroomsCountText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.FinishingType)].HeaderText = Messages.ApartmentStatusReportFinishingTypeText;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.CreatedAt)].HeaderText = Messages.ApartmentStatusReportCreatedAtText;

                        // Column Widths
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BuildingName)].Width = 180;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.FloorNumber)].Width = 70;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.ApartmentNumber)].Width = 70;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BlockStatus)].Width = 120;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.ConstructionStatus)].Width = 120;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.IsActive)].Width = 80;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.Area)].Width = 70;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.RoomsCount)].Width = 70;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BathroomsCount)].Width = 70;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.FinishingType)].Width = 120;
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.CreatedAt)].Width = 130;

                        dgvReport.SetCountFormat(
                            nameof(ApartmentStatusReportItemResponse.FloorNumber),
                            nameof(ApartmentStatusReportItemResponse.BathroomsCount),
                            nameof(ApartmentStatusReportItemResponse.RoomsCount)
                        );

                        dgvReport.SetDecimalFormat(
                            nameof(ApartmentStatusReportItemResponse.Area)
                        );

                        break;
                    }

                case enReportTypeFilter.BuildingProfitability:
                    {
                        if (dgvReport.Columns.Count != 8)
                            throw new Exception();

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.BuildingId)].Visible = false;

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.BuildingName)].HeaderText = Messages.BuildingProfitabilityReportBuildingNameText;
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.TransactionDate)].HeaderText = Messages.BuildingProfitabilityReportTransactionDateText;

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.SalesCollected)].HeaderText = Messages.BuildingProfitabilityReportSalesCollectedText;
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.RentCollected)].HeaderText = Messages.BuildingProfitabilityReportRentCollectedText;

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.MaterialsCost)].HeaderText = Messages.BuildingProfitabilityReportMaterialsCostText;
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.ExpensesTotal)].HeaderText = Messages.BuildingProfitabilityReportExpensesTotalText;

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.Profit)].HeaderText = Messages.BuildingProfitabilityReportProfitText;

                        // Column Widths
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.BuildingName)].Width = 180;
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.TransactionDate)].Width = 130;

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.SalesCollected)].Width = 150;
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.RentCollected)].Width = 150;

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.MaterialsCost)].Width = 130;
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.ExpensesTotal)].Width = 150;

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.Profit)].Width = 130;

                        // Numeric Format
                        dgvReport.SetCountFormat(
                            nameof(BuildingProfitabilityReportItemResponse.SalesCollected),
                            nameof(BuildingProfitabilityReportItemResponse.RentCollected),
                            nameof(BuildingProfitabilityReportItemResponse.MaterialsCost),
                            nameof(BuildingProfitabilityReportItemResponse.ExpensesTotal),
                            nameof(BuildingProfitabilityReportItemResponse.Profit)
                        );

                        break;
                    }

                case enReportTypeFilter.ItemMovement:
                    {
                        if (dgvReport.Columns.Count != 12)
                            throw new Exception();

                        dgvReport.Columns[nameof(ItemMovementItemResponse.ItemId)].Visible = false;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.BuildingId)].Visible = false;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.ApartmentId)].Visible = false;

                        // Header Text
                        dgvReport.Columns[nameof(ItemMovementItemResponse.MovementType)].HeaderText = Messages.ItemMovementReportMovementTypeText;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.TransactionDate)].HeaderText = Messages.ItemMovementReportTransactionDateText;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.ItemName)].HeaderText = Messages.ItemMovementReportItemNameText;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.Category)].HeaderText = Messages.ItemMovementReportCategoryText;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.Unit)].HeaderText = Messages.ItemMovementReportUnitText;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.BuildingName)].HeaderText = Messages.ItemMovementReportBuildingNameText;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.ApartmentNumber)].HeaderText = Messages.ItemMovementReportApartmentNumberText;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.Quantity)].HeaderText = Messages.ItemMovementReportQuantityText;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.TotalCost)].HeaderText = Messages.ItemMovementReportTotalCostText;

                        // Column Widths
                        dgvReport.Columns[nameof(ItemMovementItemResponse.MovementType)].Width = 90;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.TransactionDate)].Width = 100;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.ItemName)].Width = 140;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.Category)].Width = 110;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.Unit)].Width = 80;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.BuildingName)].Width = 120;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.ApartmentNumber)].Width = 80;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.Quantity)].Width = 90;
                        dgvReport.Columns[nameof(ItemMovementItemResponse.TotalCost)].Width = 110;

                        // Date Format
                        dgvReport.Columns[nameof(ItemMovementItemResponse.TransactionDate)]
                            .DefaultCellStyle.Format = "yyyy/MM/dd";

                        // Numeric Format
                        dgvReport.SetCountFormat(
                            nameof(ItemMovementItemResponse.Quantity),
                            nameof(ItemMovementItemResponse.TotalCost)
                        );

                        break;
                    }

                case enReportTypeFilter.PurchaseInvoiceBalances:
                    {
                        if (dgvReport.Columns.Count != 11)
                            throw new Exception();

                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.PurchaseInvoiceId)].Visible = false;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.PersonId)].Visible = false;

                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.InvoiceDate)].HeaderText = Messages.PurchaseInvoiceBalancesReportInvoiceDateText;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.SupplierName)].HeaderText = Messages.PurchaseInvoiceBalancesReportSupplierNameText;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.SupplierInvoiceNumber)].HeaderText = Messages.PurchaseInvoiceBalancesReportSupplierInvoiceNumberText;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.SubTotal)].HeaderText = Messages.PurchaseInvoiceBalancesReportSubTotalText;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.DiscountAmount)].HeaderText = Messages.PurchaseInvoiceBalancesReportDiscountAmountText;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.AdditionalCosts)].HeaderText = Messages.PurchaseInvoiceBalancesReportAdditionalCostsText;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.TotalAmount)].HeaderText = Messages.PurchaseInvoiceBalancesReportTotalAmountText;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.PaidAmount)].HeaderText = Messages.PurchaseInvoiceBalancesReportPaidAmountText;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.RemainingAmount)].HeaderText = Messages.PurchaseInvoiceBalancesReportRemainingAmountText;

                        // Column Widths
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.InvoiceDate)].Width = 100;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.SupplierName)].Width = 150;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.SupplierInvoiceNumber)].Width = 100;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.SubTotal)].Width = 100;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.DiscountAmount)].Width = 100;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.AdditionalCosts)].Width = 80;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.TotalAmount)].Width = 100;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.PaidAmount)].Width = 100;
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.RemainingAmount)].Width = 100;

                        // Numeric Format
                        dgvReport.SetCountFormat(
                            nameof(PurchaseInvoiceBalancesReportItemResponse.SubTotal),
                            nameof(PurchaseInvoiceBalancesReportItemResponse.DiscountAmount),
                            nameof(PurchaseInvoiceBalancesReportItemResponse.AdditionalCosts),
                            nameof(PurchaseInvoiceBalancesReportItemResponse.TotalAmount),
                            nameof(PurchaseInvoiceBalancesReportItemResponse.PaidAmount),
                            nameof(PurchaseInvoiceBalancesReportItemResponse.RemainingAmount)
                        );

                        break;
                    }

                case enReportTypeFilter.RentalInstallmentBalances:
                    {
                        if (dgvReport.Columns.Count != 17)
                            throw new Exception();

                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.RentalInstallmentId)].Visible = false;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.RentalContractId)].Visible = false;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.ApartmentId)].Visible = false;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.BuildingId)].Visible = false;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PersonId)].Visible = false;

                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.BuildingName)].HeaderText = Messages.RentalInstallmentBalancesReportBuildingNameText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.ApartmentNumber)].HeaderText = Messages.RentalInstallmentBalancesReportApartmentNumberText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.CustomerName)].HeaderText = Messages.RentalInstallmentBalancesReportCustomerNameText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.CustomerPhone)].HeaderText = Messages.RentalInstallmentBalancesReportCustomerPhoneText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.InstallmentNumber)].HeaderText = Messages.RentalInstallmentBalancesReportInstallmentNumberText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PeriodStartDate)].HeaderText = Messages.RentalInstallmentBalancesReportPeriodStartDateText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PeriodEndDate)].HeaderText = Messages.RentalInstallmentBalancesReportPeriodEndDateText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.DueDate)].HeaderText = Messages.RentalInstallmentBalancesReportDueDateText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.Amount)].HeaderText = Messages.RentalInstallmentBalancesReportAmountText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PaidAmount)].HeaderText = Messages.RentalInstallmentBalancesReportPaidAmountText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.RemainingAmount)].HeaderText = Messages.RentalInstallmentBalancesReportRemainingAmountText;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.IsOverdue)].HeaderText = Messages.RentalInstallmentBalancesReportIsOverdueText;

                        // Column Widths
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.BuildingName)].Width = 120;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.ApartmentNumber)].Width = 80;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.CustomerName)].Width = 140;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.CustomerPhone)].Width = 80;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.InstallmentNumber)].Width = 60;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PeriodStartDate)].Width = 90;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PeriodEndDate)].Width = 90;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.DueDate)].Width = 90;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.Amount)].Width = 100;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PaidAmount)].Width = 90;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.RemainingAmount)].Width = 90;
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.IsOverdue)].Width = 65;

                        // Numeric Format
                        dgvReport.SetCountFormat(
                            nameof(RentalInstallmentBalancesReportItemResponse.Amount),
                            nameof(RentalInstallmentBalancesReportItemResponse.PaidAmount),
                            nameof(RentalInstallmentBalancesReportItemResponse.RemainingAmount)
                        );

                        break;
                    }

                case enReportTypeFilter.SalesContractBalances:
                    {
                        if (dgvReport.Columns.Count != 18)
                            throw new Exception();

                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.SalesContractId)].Visible = false;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ApartmentId)].Visible = false;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.BuildingId)].Visible = false;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.PersonId)].Visible = false;

                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ContractDate)].HeaderText = Messages.SalesContractBalancesReportContractDateText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.BuildingName)].HeaderText = Messages.SalesContractBalancesReportBuildingNameText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ApartmentNumber)].HeaderText = Messages.SalesContractBalancesReportApartmentNumberText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.CustomerName)].HeaderText = Messages.SalesContractBalancesReportCustomerNameText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.CustomerPhone)].HeaderText = Messages.SalesContractBalancesReportCustomerPhoneText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.PaymentType)].HeaderText = Messages.SalesContractBalancesReportPaymentTypeText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ContractPrice)].HeaderText = Messages.SalesContractBalancesReportContractPriceText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.DownPayment)].HeaderText = Messages.SalesContractBalancesReportDownPaymentText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.DownPaymentPaid)].HeaderText = Messages.SalesContractBalancesReportDownPaymentPaidText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.InstallmentsTotal)].HeaderText = Messages.SalesContractBalancesReportInstallmentsTotalText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.InstallmentsPaid)].HeaderText = Messages.SalesContractBalancesReportInstallmentsPaidText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.TotalPaid)].HeaderText = Messages.SalesContractBalancesReportTotalPaidText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.RemainingAmount)].HeaderText = Messages.SalesContractBalancesReportRemainingAmountText;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.IsCompleted)].HeaderText = Messages.SalesContractBalancesReportIsCompletedText;

                        // Column Widths
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ContractDate)].Width = 65;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.BuildingName)].Width = 105;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ApartmentNumber)].Width = 50;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.CustomerName)].Width = 125;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.CustomerPhone)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.PaymentType)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ContractPrice)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.DownPayment)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.DownPaymentPaid)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.InstallmentsTotal)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.InstallmentsPaid)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.TotalPaid)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.RemainingAmount)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.IsCompleted)].Width = 60;

                        // Numeric Format
                        dgvReport.SetCountFormat(
                            nameof(SalesContractBalancesReportItemResponse.ContractPrice),
                            nameof(SalesContractBalancesReportItemResponse.DownPayment),
                            nameof(SalesContractBalancesReportItemResponse.DownPaymentPaid),
                            nameof(SalesContractBalancesReportItemResponse.InstallmentsTotal),
                            nameof(SalesContractBalancesReportItemResponse.InstallmentsPaid),
                            nameof(SalesContractBalancesReportItemResponse.TotalPaid),
                            nameof(SalesContractBalancesReportItemResponse.RemainingAmount)
                        );

                        break;
                    }

                default:
                    {
                        break;
                    }
            }

            btnRefresh.Enabled = true;
        }


        private void dgvReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string columnName = dgvReport.Columns[e.ColumnIndex].Name;

            // التشطيب اختياري في الداتابيز (NULL = لم يُحدد)
            if (columnName == nameof(ApartmentStatusReportItemResponse.FinishingType)
                && (e.Value == null || e.Value == DBNull.Value))
            {
                e.Value = "غير محدد";
                e.FormattingApplied = true;
                return;
            }

            if (e.Value == null || e.Value == DBNull.Value)
                return;

            switch (columnName)
            {
                case nameof(ApartmentStatusReportItemResponse.BlockStatus):
                    SetEnumText(e, typeof(enBlockStatus));
                    break;

                case nameof(ApartmentStatusReportItemResponse.ConstructionStatus):
                    SetEnumText(e, typeof(enApartmentConstructionStatus));
                    break;

                case nameof(ApartmentStatusReportItemResponse.FinishingType):
                    SetEnumText(e, typeof(enFinishingType));
                    break;

                case nameof(ItemMovementItemResponse.Category):
                    SetEnumText(e, typeof(enItemCategory));
                    break;

                case nameof(ItemMovementItemResponse.Unit):
                    SetEnumText(e, typeof(enItemUnit));
                    break;

                case nameof(ItemMovementItemResponse.MovementType):
                    SetEnumText(e, typeof(enMovementType));
                    break;

                case nameof(SalesContractBalancesReportItemResponse.PaymentType):
                    SetEnumText(e, typeof(enSalePaymentType));
                    break;
            }
        }


        private static void SetEnumText(DataGridViewCellFormattingEventArgs e, Type enumType)
        {
            e.Value = ((Enum)Enum.ToObject(enumType, Convert.ToByte(e.Value))).GetDisplayName();
            e.FormattingApplied = true;
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportExcel(dgvReport);
        }

         
    }
}
