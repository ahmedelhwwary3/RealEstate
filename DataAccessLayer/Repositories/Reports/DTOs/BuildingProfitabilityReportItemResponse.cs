using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Reports.DTOs
{
    public class BuildingProfitabilityReportItemResponse
    {
        public long BuildingId { get; set; }
        public string BuildingName { get; set; }

        public DateTime TransactionDate { get; set ; }

        public decimal SalesCollected { get; set; }
        public decimal RentCollected { get; set; }

        public decimal MaterialsCost { get; set; }
        public decimal ExpensesTotal { get; set; }

        public decimal Profit { get; set; }
    }
}
