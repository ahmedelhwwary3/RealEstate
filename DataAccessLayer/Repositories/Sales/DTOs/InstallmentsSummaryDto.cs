using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Sales.DTOs
{
    public sealed class InstallmentsSummaryDto
    {
        // Counts
        public int TotalInstallmentsCount { get; set; } 
        public int PaidInstallmentsCount { get; set; }     // RemainingAmount <= 0
        public int UnpaidInstallmentsCount { get; set; }   // RemainingAmount > 0
        public int OverdueInstallmentsCount { get; set; }  // IsOverdue = 1

        // Amounts
        public decimal TotalInstallmentsAmount { get; set; }
        public decimal PaidInstallmentsAmount { get; set; }
        public decimal RemainingInstallmentsAmount { get; set; }
        public decimal OverdueInstallmentsAmount { get; set; }

        /// <summary>
        /// Total still owed on sales contracts = unpaid down payment + unpaid installments.
        /// Source: SUM(vw_SalesContractBalances.RemainingAmount). This is the main "remaining" figure.
        /// </summary>
        public decimal ContractsRemainingAmount { get; set; }

        // Progress bar segments (display only, computed in the mapper)
        public decimal PaidPercentage =>
            TotalInstallmentsAmount == 0 ? 0 : Math.Round(PaidInstallmentsAmount / TotalInstallmentsAmount * 100, 1);

        public decimal OverduePercentage =>
            TotalInstallmentsAmount == 0 ? 0 : Math.Round(OverdueInstallmentsAmount / TotalInstallmentsAmount * 100, 1);

        public decimal RemainingInstallmentsPercentage =>
           TotalInstallmentsAmount == 0 ? 0 : Math.Round(RemainingInstallmentsAmount / TotalInstallmentsAmount * 100, 1); 
    }
}
