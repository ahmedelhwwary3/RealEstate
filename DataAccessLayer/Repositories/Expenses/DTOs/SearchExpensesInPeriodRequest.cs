using DataAccessLayer.Repositories.Expenses.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Expenses.DTOs
{
    public class SearchExpensesInPeriodRequest
    {
        public DateOnly MinDate { get; set; }
        public DateOnly MaxDate { get; set; }

        public string SearchText { get; set; }
        public enExpenseCategory? Category { get; set; }
        public long? BuildingId { get; set; }
    }
}
