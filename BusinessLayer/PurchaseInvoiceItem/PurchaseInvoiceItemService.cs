

using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using RepositoryLayer.Repositories.PurchaseInvoiceItems;

namespace BusinessLayer.PurchaseInvoiceItem;

public class PurchaseInvoiceItemService : IPurchaseInvoiceItemService
{
    private readonly IPurchaseInvoiceItemRepository _repo;

    public PurchaseInvoiceItemService(IPurchaseInvoiceItemRepository repo)
    {
        _repo = repo;
    }

    public List<InvoiceItemResponse> GetInvoiceItemsByInvoiceId(long invoiceId)
    {
        return _repo.GetInvoiceItemsByInvoiceId(invoiceId);
    }
}
