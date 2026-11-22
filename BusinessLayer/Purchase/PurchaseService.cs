using DataAccessLayer.Repositories.Purchases;
using DataAccessLayer.Repositories.Purchases.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Purchase
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchasesQuery _query;
        public PurchaseService(IPurchasesQuery query)
        {
            _query = query;
        }
        public async Task<GetPurchasesOverviewResponse> GetPurchaseOverviewAsync()
        {
            return await _query.GetPurchaseOverviewAsync();
        }
    }
}
