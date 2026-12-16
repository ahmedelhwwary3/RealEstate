using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using DataAccessLayer.Repositories.Purchases.DTOs;
using DataAccessLayer.Repositories.Sales.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLayer.Purchase
{
    public interface IPurchaseService
    {
        GetPurchasesOverviewResponse GetPurchaseOverview();
        List<PurchaseInvoicesItemResponse> SearchPurchaseInvoices(SearchPurchaseInvoicesRequest request);
    }
}
