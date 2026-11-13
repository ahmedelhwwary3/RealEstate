using RepositoryLayer.Repositories.RentalContracts;

namespace BusinessLayer.RentalContracts;

public class RentalContractService : IRentalContractService
{
    private readonly IRentalContractRepository _repo;

    public RentalContractService(IRentalContractRepository repo)
    {
        _repo = repo;
    }
}
