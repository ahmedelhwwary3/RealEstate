

using RepositoryLayer.Repositories.PurchaseInvoices;

namespace BusinessLayer.PurchaseInvoice;

public class PurchaseInvoiceService : IPurchaseInvoiceService
{
    private readonly IPurchaseInvoiceRepository _repo;

    public PurchaseInvoiceService(IPurchaseInvoiceRepository repo)
    {
        _repo = repo;
    }
}
