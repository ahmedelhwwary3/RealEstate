using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.Purchases.DTOs
{
    public class GetPurchasesOverviewResponse
    {
        public PurchasingOverviewDto PurchasingOverview { get; set; }
        

        public SupplierPaymentsOverviewDto SupplierPaymentsOverview { get; set; }
        
        public InventoryOverviewDto InventoryOverview { get; set; }
    }
}
