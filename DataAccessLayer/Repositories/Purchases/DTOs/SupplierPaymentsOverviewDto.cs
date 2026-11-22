using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Purchases.DTOs
{
    public class SupplierPaymentsOverviewDto
    {
        public decimal TotalSupplierPaymentsValue { get; set; }

        public int PaidInvoicesCount { get; set; }

        public decimal PaidInvoicesValue { get; set; }

        public decimal PaidInvoicesPercentage { get; set; }

        public int PartiallyPaidInvoicesCount { get; set; }

        public decimal PartiallyPaidInvoicesValue { get; set; }

        public decimal PartiallyPaidInvoicesPercentage { get; set; }

        public int UnpaidInvoicesCount { get; set; }

        public decimal UnpaidInvoicesValue { get; set; }

        public decimal UnpaidInvoicesPercentage { get; set; }

        public decimal TotalInvoicesPercentage { get; set; }

        public decimal OutstandingPurchaseBalances { get; set; }

    }
}
