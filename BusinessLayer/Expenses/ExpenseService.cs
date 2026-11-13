using RepositoryLayer.Repositories.Expenses;

namespace BusinessLayer.Expenses;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _repo;

    public ExpenseService(IExpenseRepository repo)
    {
        _repo = repo;
    }
}
