

using DataAccessLayer.Repositories.Purchases.DTOs;

namespace DataAccessLayer.Repositories.Purchases
{
    public interface IPurchasesQuery
    {
        GetPurchasesOverviewResponse GetPurchaseOverview();
    }
}
