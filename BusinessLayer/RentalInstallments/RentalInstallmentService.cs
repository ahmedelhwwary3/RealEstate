using RepositoryLayer.Repositories.RentalInstallments;

namespace BusinessLayer.RentalInstallments;

public class RentalInstallmentService : IRentalInstallmentService
{
    private readonly IRentalInstallmentRepository _repo;

    public RentalInstallmentService(IRentalInstallmentRepository repo)
    {
        _repo = repo;
    }
}
