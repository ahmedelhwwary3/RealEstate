using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;

namespace RepositoryLayer.Repositories.PurchaseInvoiceItems
{
    public interface IPurchaseInvoiceItemRepository : IRepository<DataAccessLayer.Entities.PurchaseInvoiceItem>
    {
        List<InvoiceItemResponse> GetInvoiceItemsByInvoiceId(long invoiceId);
    }
}
