using DataAccessLayer.Repositories.Expenses.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Expenses.DTOs
{
    public class UpdateExpenseRequest
    {
        public long ExpenseId { get; set; }
        public long UserId { get; set; }
        public long BuidlingId { get; set; }
        public long? ApartmentId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateOnly ExpenseDate { get; set; }
        public enExpenseCategory Category { get; set; }
    }
}
