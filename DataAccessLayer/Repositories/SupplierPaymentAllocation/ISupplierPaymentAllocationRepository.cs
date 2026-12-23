using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;

namespace RepositoryLayer.Repositories.SupplierPaymentAllocations
{
    public interface ISupplierPaymentAllocationRepository : IRepository<SupplierPaymentAllocation>
    {
        List<SupplierPaymentAllocationItemResponse> SearchPayments(SearchSupplierInvoiceRequest request);
        GetPeriodResponse? GetPeriod(string searchText);
    }
}
