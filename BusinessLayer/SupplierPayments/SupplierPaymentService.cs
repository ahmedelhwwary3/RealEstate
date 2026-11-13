using RepositoryLayer.Repositories.SupplierPayments;

namespace BusinessLayer.SupplierPayments;

public class SupplierPaymentService : ISupplierPaymentService
{
    private readonly ISupplierPaymentRepository _repo;

    public SupplierPaymentService(ISupplierPaymentRepository repo)
    {
        _repo = repo;
    }
}
