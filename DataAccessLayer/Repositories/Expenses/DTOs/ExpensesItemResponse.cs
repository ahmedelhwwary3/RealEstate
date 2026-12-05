using DataAccessLayer.Repositories.Expenses.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Expenses.DTOs
{
    public class ExpensesItemResponse
    { 
        public long? ApartmentId { get; set; }
        public long BuildingId { get; set; }
        public long ExpenseId { get; set; }
        public string? ApartmentNumber { get; set; }
        public int? FloorNumber { get; set; } 
        public decimal Amount { get; set; }
        public enExpenseCategory ExpenseCategory { get; set; }
        public DateOnly ExpenseDate { get; set; } 
        public string BuildingName { get; set; } 
        public string Description { get; set; }
    }
}
