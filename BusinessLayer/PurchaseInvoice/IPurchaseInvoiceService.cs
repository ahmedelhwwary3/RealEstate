using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;

namespace BusinessLayer.PurchaseInvoice;

public interface IPurchaseInvoiceService
{
    GetPeriodResponse? GetPeriod(GetPurchaseInvoicesPeriodRequest request);
    IsSuccessAddResponse Add(AddPurchaseInvoiceRequest request);
}
