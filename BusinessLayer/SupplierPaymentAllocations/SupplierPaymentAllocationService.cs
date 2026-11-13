using RepositoryLayer.Repositories.SupplierPaymentAllocations;

namespace BusinessLayer.SupplierPaymentAllocations;

public class SupplierPaymentAllocationService : ISupplierPaymentAllocationService
{
    private readonly ISupplierPaymentAllocationRepository _repo;

    public SupplierPaymentAllocationService(ISupplierPaymentAllocationRepository repo)
    {
        _repo = repo;
    }
}
