using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Sales.DTOs
{
    public sealed class SalesSummaryDto
    {
        public int ContractsCount { get; set; }
        public decimal TotalContractsValue { get; set; }

        public int CashContractsCount { get; set; }
        public decimal CashContractsValue { get; set; }

        /// <summary>
        /// Share of the grand total value (0-100). Display only.
        /// </summary>
        public decimal CashValuePercentage { get; set; }

        public int InstallmentContractsCount { get; set; }
        public decimal InstallmentContractsValue { get; set; }

        /// <summary>
        /// Share of the grand total value (0-100). Display only.
        /// </summary>
        public decimal InstallmentValuePercentage { get; set; }


        public decimal TotalCollected { get; set; }
        public decimal DownPaymentCollected { get; set; }      // AllocationType 1
        public decimal InstallmentsCollected { get; set; }     // AllocationType 2

        /// <summary>TotalContractsValue - TotalCollected. Used for the sanity check.</summary>
        public decimal TotalRemaining { get; set; }

        /// <summary>Collected / total contracts value (0-100). Display only.</summary>
        public decimal CollectionRate => TotalContractsValue == 0 ? 0 : Math.Round(TotalCollected / TotalContractsValue * 100, 1);
    }
}
