using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Expenses.DTOs
{
    public class GetExpensePeriodRequest
    {
        public long? BuildingId { get; set; }
        public string SearchText { get; set; }
    }
}
