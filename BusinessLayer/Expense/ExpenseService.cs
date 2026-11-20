 
using RepositoryLayer.Repositories.Expenses;

namespace BusinessLayer.Expense;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _repo;

    public ExpenseService(IExpenseRepository repo)
    {
        _repo = repo;
    }
}
