using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;

namespace BusinessLayer.PurchaseInvoice;

public interface IPurchaseInvoiceService
{
    GetPeriodResponse? GetPeriod(GetPurchaseInvoicesPeriodRequest request);
    IsSuccessAddResponse Add(AddPurchaseInvoiceRequest request);
    List<LookupDTO> GetUnpaidCompletedInvoicesLookUp(long personId);
    decimal? GetRemainingAmount(long purchaseInvoiceId);
    IsSuccessResponse DeleteWithPaymentsAndItems(long purchaseInvoiceId ,long userId);
    long? GetPersonId(long invoiceId);
    GetInvoiceDetailsResponse? GetInvoiceDetails(long invoiceId);
}
