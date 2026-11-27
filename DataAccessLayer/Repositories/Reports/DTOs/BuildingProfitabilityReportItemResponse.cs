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

        private decimal _profit;

        public decimal Profit
        {
            get => _profit > 0 ? _profit : 0;
            set => _profit = value;
        }

        public decimal Loss => _profit < 0 ? Math.Abs(_profit) : 0;
    }
}
