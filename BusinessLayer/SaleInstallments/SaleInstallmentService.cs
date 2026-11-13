using RepositoryLayer.Repositories.SaleInstallments;

namespace BusinessLayer.SaleInstallments;

public class SaleInstallmentService : ISaleInstallmentService
{
    private readonly ISaleInstallmentRepository _repo;

    public SaleInstallmentService(ISaleInstallmentRepository repo)
    {
        _repo = repo;
    }
}
