using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Purchases.DTOs
{
    public class PurchasingOverviewDto
    {
        public int TotalPurchaseInvoicesCount { get; set; }

        public decimal TotalPurchaseInvoicesValue { get; set; }

        public int TotalSuppliersCount { get; set; }
    }
}
