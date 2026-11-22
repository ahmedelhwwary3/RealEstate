using DataAccessLayer.Repositories.Purchases.DTOs;
using DataAccessLayer.Repositories.Sales.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Purchase
{
    public interface IPurchaseService
    {
        Task<GetPurchasesOverviewResponse> GetPurchaseOverviewAsync();
    }
}
