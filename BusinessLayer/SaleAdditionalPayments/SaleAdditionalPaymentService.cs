using RepositoryLayer.Repositories.SaleAdditionalPayments;

namespace BusinessLayer.SaleAdditionalPayments;

public class SaleAdditionalPaymentService : ISaleAdditionalPaymentService
{
    private readonly ISaleAdditionalPaymentRepository _repo;

    public SaleAdditionalPaymentService(ISaleAdditionalPaymentRepository repo)
    {
        _repo = repo;
    }
}
