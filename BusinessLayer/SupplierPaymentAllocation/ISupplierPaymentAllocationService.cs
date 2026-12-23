using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;

namespace BusinessLayer.SupplierPaymentAllocation;

public interface ISupplierPaymentAllocationService
{
    List<SupplierPaymentAllocationItemResponse> SearchPayments(SearchSupplierInvoiceRequest request);
    GetPeriodResponse? GetPeriod(string searchText); 
}
