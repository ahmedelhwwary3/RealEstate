using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.Expenses.DTOs
{
    public class GetExpensePeriodRequest
    {
        public long? BuildingId { get; set; }
        public string SearchText { get; set; }
    }
}
