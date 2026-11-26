
using BusinessLayer.Helpers;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using RepositoryLayer.Repositories.Expenses;

namespace BusinessLayer.Expense;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _repo;

    public ExpenseService(IExpenseRepository repo)
    {
        _repo = repo;
    }
    public List<LookupDTO> GetCategoriesLookUp()
    {
        var categories = Enum.GetValues<enExpenseCategory>()
            .Select(ct => new LookupDTO
            {
                Id = (long?)ct,
                Name = ct.GetDisplayName()
            })
            .ToList();

        return categories;
    }

    public async Task<List<ExpensesItemResponse>> GetExpensesInPeriodAsync(GetExpensesInPeriodRequest request)
    {
        return await _repo.GetExpensesInPeriodAsync(request);
    }

    public async Task<GetExpensePeriodResponse?> GetPeriodAsync(GetExpensePeriodRequest request)
    {
        return await _repo.GetPeriodAsync(request);
    }
}
