using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;

namespace RepositoryLayer.Repositories.Expenses
{
    public interface IExpenseRepository : IRepository< Expense>
    {
        Task<GetPeriodResponse?> GetPeriodAsync(GetExpensePeriodRequest request);
        Task<List<ExpensesItemResponse>> SearchExpensesInPeriodAsync(SearchExpensesInPeriodRequest request);
        Task<GetExpenseResponse?> GetExpenseByIdAsync(long Id);
    }
}
