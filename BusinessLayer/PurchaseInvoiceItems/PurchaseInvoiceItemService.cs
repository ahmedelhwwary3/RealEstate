using RepositoryLayer.Repositories.PurchaseInvoiceItems;

namespace BusinessLayer.PurchaseInvoiceItems;

public class PurchaseInvoiceItemService : IPurchaseInvoiceItemService
{
    private readonly IPurchaseInvoiceItemRepository _repo;

    public PurchaseInvoiceItemService(IPurchaseInvoiceItemRepository repo)
    {
        _repo = repo;
    }
}
