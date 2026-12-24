using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;

namespace BusinessLayer.PurchaseInvoiceItem;

public interface IPurchaseInvoiceItemService
{
    List<InvoiceItemResponse> GetInvoiceItemsByInvoiceId(long invoiceId);
}
