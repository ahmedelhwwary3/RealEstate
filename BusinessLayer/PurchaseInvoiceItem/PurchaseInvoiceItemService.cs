 

using RepositoryLayer.Repositories.PurchaseInvoiceItems;

namespace BusinessLayer.PurchaseInvoiceItem;

public class PurchaseInvoiceItemService : IPurchaseInvoiceItemService
{
    private readonly IPurchaseInvoiceItemRepository _repo;

    public PurchaseInvoiceItemService(IPurchaseInvoiceItemRepository repo)
    {
        _repo = repo;
    }
}
