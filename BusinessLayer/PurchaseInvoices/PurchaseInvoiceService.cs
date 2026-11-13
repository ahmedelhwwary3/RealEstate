using RepositoryLayer.Repositories.PurchaseInvoices;

namespace BusinessLayer.PurchaseInvoices;

public class PurchaseInvoiceService : IPurchaseInvoiceService
{
    private readonly IPurchaseInvoiceRepository _repo;

    public PurchaseInvoiceService(IPurchaseInvoiceRepository repo)
    {
        _repo = repo;
    }
}
