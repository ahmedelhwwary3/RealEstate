using RepositoryLayer.Repositories.FinancialReversals;

namespace BusinessLayer.FinancialReversals;

public class FinancialReversalService : IFinancialReversalService
{
    private readonly IFinancialReversalRepository _repo;

    public FinancialReversalService(IFinancialReversalRepository repo)
    {
        _repo = repo;
    }
}
