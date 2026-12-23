
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;
using RepositoryLayer.Repositories.SupplierPaymentAllocations;
using RepositoryLayer.Repositories.SupplierPayments;

namespace BusinessLayer.SupplierPaymentAllocation;

public class SupplierPaymentAllocationService : ISupplierPaymentAllocationService
{
    private readonly ISupplierPaymentAllocationRepository _repo; 

    public SupplierPaymentAllocationService(
        ISupplierPaymentAllocationRepository repo )
    {
        _repo = repo; 
    } 

    public GetPeriodResponse? GetPeriod(string searchText)
    {
        return _repo.GetPeriod(searchText);
    }

    public List<SupplierPaymentAllocationItemResponse> SearchPayments(SearchSupplierInvoiceRequest request)
    {
        return _repo.SearchPayments(request);
    }
}
