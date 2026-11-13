using RepositoryLayer.Repositories.OtherIncomes;

namespace BusinessLayer.OtherIncomes;

public class OtherIncomeService : IOtherIncomeService
{
    private readonly IOtherIncomeRepository _repo;

    public OtherIncomeService(IOtherIncomeRepository repo)
    {
        _repo = repo;
    }
}
