using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class GetDepositsSummaryResponse
    {
        public long RentalContractsCount { get; set; }
        public decimal TotalRentalContractsDepositsAmount { get; set; }

        public long RefundedDepositContractsCount { get; set; }
        public decimal TotalContractsRefundedDepositsAmount { get; set; }
        public decimal ContractsRefundedDepositsAmountPercentage =>
             TotalRentalContractsDepositsAmount == 0 ? 0 :
             Math.Round((TotalContractsRefundedDepositsAmount / TotalRentalContractsDepositsAmount * 100m), 2);

        public long ContractsPartiallyRefundedDepositCount { get; set; }
        public decimal TotalContractsPartiallyRefundedDepositAmount { get; set; }
        public decimal TotalContractsPartiallyRefundedDepositPercentage =>
            TotalRentalContractsDepositsAmount == 0 ? 0 :
            Math.Round((TotalContractsPartiallyRefundedDepositAmount / TotalRentalContractsDepositsAmount * 100m), 2);

        public long ContractsNotRefundedDepositCount { get; set; }
        public decimal TotalContractsNotRefundedDepositAmount { get; set; }
        public decimal TotalContractsFullyNotRefundedDepositPercentage =>
            TotalRentalContractsDepositsAmount == 0 ? 0 :
            Math.Round((TotalContractsNotRefundedDepositAmount / TotalRentalContractsDepositsAmount * 100m), 2);



    }
}
