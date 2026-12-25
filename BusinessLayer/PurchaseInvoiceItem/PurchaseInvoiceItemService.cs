

using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using DataAccessLayer.Repositories.Purchases;
using DataAccessLayer.Repositories.Purchases.DTOs;
using RepositoryLayer.Repositories.PurchaseInvoiceItems;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BusinessLayer.PurchaseInvoiceItem;

public class PurchaseInvoiceItemService : IPurchaseInvoiceItemService
{
    private readonly IPurchaseInvoiceItemRepository _repo; 

    public PurchaseInvoiceItemService(  IPurchaseInvoiceItemRepository repo )
    {
        _repo = repo; 
    }

    public List<InvoiceItemResponse> GetInvoiceItemsByInvoiceId(long invoiceId)
    {
        return _repo.GetInvoiceItemsByInvoiceId(invoiceId);
    }

    public GetPeriodResponse? GetPeriod(GetPurchasedItemsPeriodRequest request)
    {
        return _repo.GetPeriod(request);
    }
}
