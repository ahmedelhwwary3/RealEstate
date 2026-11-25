using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Global.Extensions
{
    public static class DataGridViewExtensions
    {
        public static void SetCountFormat(this DataGridView grid, params string[] columnNames) 
        {
            foreach (string columnName in columnNames)
            {
                grid.Columns[columnName]
                    .DefaultCellStyle.Format = "N0";
            }
        }

        public static void SetDecimalFormat(this DataGridView grid, params string[] columnNames)  
        {
            foreach (string columnName in columnNames)
            {
                grid.Columns[columnName]
                    .DefaultCellStyle.Format = "N2";
            }
        }
    }
}
