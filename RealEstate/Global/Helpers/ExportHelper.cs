using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                        var headerRange = worksheet.Range(
                            1, 1, 1, columns.Count);

                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor =
                            XLColor.LightBlue;

                        headerRange.Style.Alignment.Horizontal =
                            XLAlignmentHorizontalValues.Center;

                        // إضافة بيانات التقرير
                        int excelRow = 2;

                        foreach (DataGridViewRow row in dgv.Rows)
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
    }
}
