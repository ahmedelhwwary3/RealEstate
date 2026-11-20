 
using RepositoryLayer.Repositories.SupplierPaymentAllocations;

namespace BusinessLayer.SupplierPaymentAllocation;

public class SupplierPaymentAllocationService : ISupplierPaymentAllocationService
{
    private readonly ISupplierPaymentAllocationRepository _repo;

    public SupplierPaymentAllocationService(ISupplierPaymentAllocationRepository repo)
    {
        _repo = repo;
    }
}
