

using RepositoryLayer.Repositories.RentalContracts;

namespace BusinessLayer.RentalContract;

public class RentalContractService : IRentalContractService
{
    private readonly IRentalContractRepository _repo;

    public RentalContractService(IRentalContractRepository repo)
    {
        _repo = repo;
    }
}
