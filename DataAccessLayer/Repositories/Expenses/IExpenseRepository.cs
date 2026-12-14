using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;

namespace RepositoryLayer.Repositories.Expenses
{
    public interface IExpenseRepository : IRepository< Expense>
    {
        GetPeriodResponse? GetPeriod(GetExpensePeriodRequest request);
        List<ExpensesItemResponse> SearchExpensesInPeriod(SearchExpensesInPeriodRequest request);
        GetExpenseResponse? GetExpenseById(long Id);
    }
}
