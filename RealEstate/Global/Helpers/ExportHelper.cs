using BusinessLayer.Helpers;
using ClosedXML.Excel;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Apartments.Enum;
using DataAccessLayer.Repositories.Buildings.DTOs;
using DataAccessLayer.Repositories.Buildings.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Expenses.Enums;
using DataAccessLayer.Repositories.Items.DTOs;
using DataAccessLayer.Repositories.Items.Enums;
using DataAccessLayer.Repositories.People.DTOs;
using DataAccessLayer.Repositories.People.Enums;
using DataAccessLayer.Repositories.Purchases.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace RealEstate.Global.Helpers
{
    public class ExportHelper
    {

        public static void SetExcelCellValue(IXLCell cell, object value)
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

        public static void ExportExcel(DataGridView dgv)
        {
            if (dgv.Rows.Count == 0)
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
                        var columns = dgv.Columns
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
                        if (columns.Count > 0)
                        {
                            var headerRange = worksheet.Range(
                                1, 1, 1, columns.Count);

                            headerRange.Style.Font.Bold = true;

                            headerRange.Style.Fill.BackgroundColor =
                                XLColor.LightBlue;

                            headerRange.Style.Alignment.Horizontal =
                                XLAlignmentHorizontalValues.Center;
                        }

                        // إضافة بيانات التقرير
                        int excelRow = 2;

                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            if (row.IsNewRow)
                                continue;

                            for (int col = 0; col < columns.Count; col++)
                            {
                                var cell = row.Cells[columns[col].Index];

                                object value = GetExcelCellValue(
                                    cell.Value,
                                    columns[col].Name
                                );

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
                        if (worksheet.RangeUsed() != null)
                        {
                            worksheet.RangeUsed().SetAutoFilter();
                            worksheet.SheetView.FreezeRows(1);
                        }

                        workbook.SaveAs(saveFileDialog1.FileName);
                    }

                    MessageBox.Show("تم تصدير التقرير بنجاح.",
                        "نجاح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Process.Start(new ProcessStartInfo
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

        private static object GetExcelCellValue(
         object value,
         string columnName)
        {
            if (value == null || value == DBNull.Value)
            {
                if (columnName == nameof(ApartmentStatusReportItemResponse.FinishingType))
                    return "غير محدد";

                return null;
            }

            Type enumType = columnName switch
            {
                nameof(ApartmentStatusReportItemResponse.BlockStatus)
                    => typeof(enBlockStatus),

                nameof(ApartmentStatusReportItemResponse.ConstructionStatus)
                    => typeof(enApartmentConstructionStatus),

                nameof(ApartmentStatusReportItemResponse.FinishingType)
                    => typeof(enFinishingType),

                nameof(ItemMovementItemResponse.Category)
                    => typeof(enItemCategory),

                nameof(ItemMovementItemResponse.Unit)
                    => typeof(enItemUnit),

                nameof(ItemMovementItemResponse.MovementType)
                    => typeof(enMovementType),

                nameof(SalesContractBalancesReportItemResponse.PaymentType)
                    => typeof(enSalePaymentType),

                nameof(ExpensesItemResponse.ExpenseCategory)
                    => typeof(enExpenseCategory),

                nameof(BuildingItemResponse.BuildingConstructionStatus)
                    => typeof(enBuildingConstructionStatus),

                nameof(ApartmentItemResponse.ApartmentBlockStatus)
                    => typeof(enBlockStatus),

                nameof(ApartmentItemResponse.ApartmentFinishingType)
                    => typeof(enFinishingType),

                nameof(ApartmentItemResponse.ApartmentConstructionStatus)
                    => typeof(enApartmentConstructionStatus),

                nameof(ApartmentContractItemResponse.ContractType)
                    => typeof(enContractType),

                nameof(SearchPeopleItemResponse.PersonType)
                    => typeof(enPersonType),

                nameof(SaleContractItemResponse.SalePaymentType)
                    => typeof(enSalePaymentType),

                nameof(SaleContractInstallmentItemResponse.PaymentStatus)
                    => typeof(enInstallmentPaymentStatus),

                nameof(RentalContractItemResponse.RentalContractStatus)
                     => typeof(enRentalContractStatus),

                nameof(RentalContractInstallmentItemResponse.PayStatus) 
                => typeof(enInstallmentPaymentStatus),

                nameof(RentalInstallmentInPeriodItemResponse.PayingStatus)
                 => typeof(enInstallmentPaymentStatus),

                 nameof(RecieptItemResponse.AllocationType)
                 =>typeof(enReceiptAllocationType),

                nameof(InvoiceItemResponse.UnitCost)
                 => typeof(enItemUnit),

                nameof(InvoiceItemResponse.ItemCategory)
                 => typeof(enItemCategory),

                nameof(ItemResponse.Item_Category)
                 => typeof(enItemCategory),

                nameof(ItemResponse.Item_Unit)
                 => typeof(enItemUnit),

                nameof(AvailableForPurchaseItemResponse.AvailableItemCategory)
                 => typeof(enItemCategory),

                _ => null
            };

            if (enumType == null)
                return value;

            Enum enumValue = value is Enum e
                ? e
                : (Enum)Enum.ToObject(enumType, value);

            return enumValue.GetDisplayName();
        }


    }

}