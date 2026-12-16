

using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using DataAccessLayer.Repositories.Purchases.DTOs;

namespace DataAccessLayer.Repositories.Purchases
{
    public interface IPurchasesQuery
    {
        GetPurchasesOverviewResponse GetPurchaseOverview();
        List<PurchaseInvoicesItemResponse> SearchPurchaseInvoices(SearchPurchaseInvoicesRequest request);
    }
}
