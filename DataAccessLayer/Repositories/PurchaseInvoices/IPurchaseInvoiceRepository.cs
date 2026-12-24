using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;

namespace RepositoryLayer.Repositories.PurchaseInvoices
{
    public interface IPurchaseInvoiceRepository : IRepository<PurchaseInvoice>
    {
        GetPeriodResponse? GetPeriod(GetPurchaseInvoicesPeriodRequest request);
        long? GetNextSequence(); 
        decimal? GetRemainingAmount(long purchaseInvoiceId);
        List<LookupDTO> GetUnpaidCompletedInvoicesLookUp(long personId);
        PurchaseInvoice? GetWithPaymentsAndItems(long purchaseInvoiceId);
        long? GetPersonId(long invoiceId); 
        GetInvoiceDetailsResponse? GetInvoiceDetails(long invoiceId);
    }

}
