using RepositoryLayer.Repositories.SalesContracts;

namespace BusinessLayer.SalesContracts;

public class SalesContractService : ISalesContractService
{
    private readonly ISalesContractRepository _repo;

    public SalesContractService(ISalesContractRepository repo)
    {
        _repo = repo;
    }
}
