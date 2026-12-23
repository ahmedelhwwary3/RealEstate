

using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;
using RepositoryLayer.Repositories.SupplierPayments;

namespace BusinessLayer.SupplierPayment;

public class SupplierPaymentService : ISupplierPaymentService
{
    private readonly ISupplierPaymentRepository _repo;

    public SupplierPaymentService(ISupplierPaymentRepository repo)
    {
        _repo = repo;
    }

}
