using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using DataAccessLayer.Repositories.Purchases.DTOs;

namespace RepositoryLayer.Repositories.PurchaseInvoiceItems
{
    public interface IPurchaseInvoiceItemRepository : IRepository<PurchaseInvoiceItem>
    {
        List<InvoiceItemResponse> GetInvoiceItemsByInvoiceId(long invoiceId);
        GetPeriodResponse? GetPeriod(GetPurchasedItemsPeriodRequest request);
        long? GetItemId(long purchaseItemId);
    }
}
