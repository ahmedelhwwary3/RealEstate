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

            buildings.Insert(0, new LookupDTO
            {
                Id = null,
                Name = Messages.AllBuildings
            });

            cbBuildings.DataSource = buildings;
            cbBuildings.DisplayMember = nameof(LookupDTO.Name);
            cbBuildings.ValueMember = nameof(LookupDTO.Id);
            cbBuildings.SelectedIndex = 0;
            cbBuildings.DropDownStyle = ComboBoxStyle.DropDownList;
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

                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BuildingName)].HeaderText = "اسم العمارة";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.FloorNumber)].HeaderText = "رقم الدور";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.ApartmentNumber)].HeaderText = "رقم الشقة";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BlockStatus)].HeaderText = "حالة الحظر";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.ConstructionStatus)].HeaderText = "حالة الإنشاء";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.IsActive)].HeaderText = "نشطة";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.Area)].HeaderText = "المساحة";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.RoomsCount)].HeaderText = "عدد الغرف";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.BathroomsCount)].HeaderText = "عدد الحمامات";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.FinishingType)].HeaderText = "نوع التشطيب";
                        dgvReport.Columns[nameof(ApartmentStatusReportItemResponse.CreatedAt)].HeaderText = "تاريخ الإنشاء";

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
                        dgvReport.SetDecimalFormat(nameof(ApartmentStatusReportItemResponse.Area));
                        break;
                    }

                case enReportTypeFilter.BuildingProfitability:
                    {
                        if (dgvReport.Columns.Count != 8)
                            throw new Exception();

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.BuildingId)].Visible = false;

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.BuildingName)].HeaderText = "اسم العمارة";
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.TransactionDate)].HeaderText = "تاريخ التقرير";

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.SalesCollected)].HeaderText = "متحصلات البيع";
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.RentCollected)].HeaderText = "متحصلات الإيجار";

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.MaterialsCost)].HeaderText = "تكلفة المواد";
                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.ExpensesTotal)].HeaderText = "إجمالي المصروفات";

                        dgvReport.Columns[nameof(BuildingProfitabilityReportItemResponse.Profit)].HeaderText = "صافي الربح";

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
                        dgvReport.Columns[nameof(ItemMovementItemResponse.MovementType)].HeaderText = "نوع الحركة";
                        dgvReport.Columns[nameof(ItemMovementItemResponse.TransactionDate)].HeaderText = "التاريخ";
                        dgvReport.Columns[nameof(ItemMovementItemResponse.ItemName)].HeaderText = "اسم الصنف";
                        dgvReport.Columns[nameof(ItemMovementItemResponse.Category)].HeaderText = "التصنيف";
                        dgvReport.Columns[nameof(ItemMovementItemResponse.Unit)].HeaderText = "الوحدة";
                        dgvReport.Columns[nameof(ItemMovementItemResponse.BuildingName)].HeaderText = "المبنى";
                        dgvReport.Columns[nameof(ItemMovementItemResponse.ApartmentNumber)].HeaderText = "الشقة";
                        dgvReport.Columns[nameof(ItemMovementItemResponse.Quantity)].HeaderText = "الكمية";
                        dgvReport.Columns[nameof(ItemMovementItemResponse.TotalCost)].HeaderText = "التكلفة";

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

                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.InvoiceDate)].HeaderText = "تاريخ الفاتورة";
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.SupplierName)].HeaderText = "اسم المورد";
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.SupplierInvoiceNumber)].HeaderText = "رقم فاتورة المورد";
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.SubTotal)].HeaderText = "الإجمالي قبل الخصم";
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.DiscountAmount)].HeaderText = "الخصم";
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.AdditionalCosts)].HeaderText = "مصاريف إضافية";
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.TotalAmount)].HeaderText = "إجمالي الفاتورة";
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.PaidAmount)].HeaderText = "المبلغ المدفوع";
                        dgvReport.Columns[nameof(PurchaseInvoiceBalancesReportItemResponse.RemainingAmount)].HeaderText = "المبلغ المتبقي";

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

                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.BuildingName)].HeaderText = "اسم العمارة";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.ApartmentNumber)].HeaderText = "رقم الشقة";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.CustomerName)].HeaderText = "اسم العميل";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.CustomerPhone)].HeaderText = "رقم الهاتف";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.InstallmentNumber)].HeaderText = "رقم القسط";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PeriodStartDate)].HeaderText = "بداية الفترة";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PeriodEndDate)].HeaderText = "نهاية الفترة";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.DueDate)].HeaderText = "تاريخ الاستحقاق";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.Amount)].HeaderText = "قيمة القسط";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.PaidAmount)].HeaderText = "المبلغ المدفوع";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.RemainingAmount)].HeaderText = "المبلغ المتبقي";
                        dgvReport.Columns[nameof(RentalInstallmentBalancesReportItemResponse.IsOverdue)].HeaderText = "متأخر";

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

                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ContractDate)].HeaderText = "تاريخ العقد";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.BuildingName)].HeaderText = "اسم العمارة";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ApartmentNumber)].HeaderText = "رقم الشقة";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.CustomerName)].HeaderText = "اسم العميل";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.CustomerPhone)].HeaderText = "رقم الهاتف";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.PaymentType)].HeaderText = "نوع السداد";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ContractPrice)].HeaderText = "قيمة العقد";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.DownPayment)].HeaderText = "مقدم التعاقد";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.DownPaymentPaid)].HeaderText = "المقدم المدفوع";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.InstallmentsTotal)].HeaderText = "إجمالي الأقساط";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.InstallmentsPaid)].HeaderText = "الأقساط المدفوعة";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.TotalPaid)].HeaderText = "إجمالي المدفوع";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.RemainingAmount)].HeaderText = "المبلغ المتبقي";
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.IsCompleted)].HeaderText = "مكتمل السداد";

                        // Column Widths
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ContractDate)].Width = 80;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.BuildingName)].Width = 120;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.ApartmentNumber)].Width = 65;
                        dgvReport.Columns[nameof(SalesContractBalancesReportItemResponse.CustomerName)].Width = 150;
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
            }
        }


        private static void SetEnumText(DataGridViewCellFormattingEventArgs e, Type enumType)
        {
            e.Value = ((Enum)Enum.ToObject(enumType, Convert.ToByte(e.Value))).GetDisplayName();
            e.FormattingApplied = true;
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات لتصديرها.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (SaveFileDialog saveFileDialog1 = new SaveFileDialog())
            {
                saveFileDialog1.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveFileDialog1.Title = "حفظ تقرير Excel";
                saveFileDialog1.FileName = "Report.xlsx";
                saveFileDialog1.DefaultExt = "xlsx";
                saveFileDialog1.AddExtension = true;

                if (saveFileDialog1.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Report");

                        // الأعمدة الظاهرة في DataGridView
                        var columns = dgvReport.Columns
                            .Cast<DataGridViewColumn>()
                            .Where(c => c.Visible)
                            .OrderBy(c => c.DisplayIndex)
                            .ToList();

                        // إضافة عناوين الأعمدة
                        for (int col = 0; col < columns.Count; col++)
                        {
                            worksheet.Cell(1, col + 1).Value =
                                columns[col].HeaderText;
                        }

                        // تنسيق العناوين
                        var headerRange = worksheet.Range(
                            1, 1, 1, columns.Count);

                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor =
                            XLColor.LightBlue;

                        headerRange.Style.Alignment.Horizontal =
                            XLAlignmentHorizontalValues.Center;

                        // إضافة بيانات التقرير
                        int excelRow = 2;

                        foreach (DataGridViewRow row in dgvReport.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            for (int col = 0; col < columns.Count; col++)
                            {
                                object value = row.Cells[columns[col].Index].Value;

                                SetExcelCellValue(
                                    worksheet.Cell(excelRow, col + 1),
                                    value
                                );
                            }

                            excelRow++;
                        }

                        // ضبط عرض الأعمدة
                        worksheet.Columns().AdjustToContents();

                        // إضافة Filter وتثبيت صف العناوين
                        worksheet.RangeUsed().SetAutoFilter();
                        worksheet.SheetView.FreezeRows(1);

                        workbook.SaveAs(saveFileDialog1.FileName); 
                    }

                    MessageBox.Show("تم تصدير التقرير بنجاح.",
                        "نجاح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = saveFileDialog1.FileName,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "حدث خطأ أثناء تصدير التقرير:\n" + ex.Message,
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void SetExcelCellValue(IXLCell cell, object value)
        {
            if (value == null || value == DBNull.Value)
            {
                cell.Value = "";
                return;
            }

            switch (value)
            {
                case string v:
                    cell.Value = v;
                    break;

                case DateTime v:
                    cell.Value = v;
                    cell.Style.DateFormat.Format = "dd/MM/yyyy";
                    break;

                case bool v:
                    cell.Value = v;
                    break;

                case decimal v:
                    cell.Value = v;
                    cell.Style.NumberFormat.Format = "#,##0.00";
                    break;

                case double v:
                    cell.Value = v;
                    cell.Style.NumberFormat.Format = "#,##0.00";
                    break;

                case float v:
                    cell.Value = v;
                    cell.Style.NumberFormat.Format = "#,##0.00";
                    break;

                case int v:
                    cell.Value = v;
                    cell.Style.NumberFormat.Format = "#,##0";
                    break;

                case long v:
                    cell.Value = v;
                    cell.Style.NumberFormat.Format = "#,##0";
                    break;

                case short v:
                    cell.Value = v;
                    cell.Style.NumberFormat.Format = "#,##0";
                    break;

                case byte v:
                    cell.Value = v;
                    cell.Style.NumberFormat.Format = "#,##0";
                    break;

                default:
                    cell.Value = value.ToString();
                    break;
            }
        }
    }
}
