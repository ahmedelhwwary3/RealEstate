using DataAccessLayer.Repositories.Purchases;
using DataAccessLayer.Repositories.Purchases.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLayer.Purchase
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchasesQuery _query;
        public PurchaseService(IPurchasesQuery query)
        {
            _query = query;
        }
        public GetPurchasesOverviewResponse GetPurchaseOverview()
        {
            return _query.GetPurchaseOverview();
        }
    }
}
