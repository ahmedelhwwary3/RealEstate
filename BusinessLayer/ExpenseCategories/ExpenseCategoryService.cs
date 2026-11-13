using RepositoryLayer.Repositories.ExpenseCategories;

namespace BusinessLayer.ExpenseCategories;

public class ExpenseCategoryService : IExpenseCategoryService
{
    private readonly IExpenseCategoryRepository _repo;

    public ExpenseCategoryService(IExpenseCategoryRepository repo)
    {
        _repo = repo;
    }
}
