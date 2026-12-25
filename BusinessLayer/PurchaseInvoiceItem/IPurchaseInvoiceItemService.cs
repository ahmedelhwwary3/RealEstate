using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using DataAccessLayer.Repositories.Purchases.DTOs;

namespace BusinessLayer.PurchaseInvoiceItem;

public interface IPurchaseInvoiceItemService
{
    List<InvoiceItemResponse> GetInvoiceItemsByInvoiceId(long invoiceId);
    GetPeriodResponse? GetPeriod(GetPurchasedItemsPeriodRequest request);
  
}
