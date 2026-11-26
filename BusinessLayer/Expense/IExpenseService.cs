using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;

namespace BusinessLayer.Expense;

public interface IExpenseService
{
    Task<GetExpensePeriodResponse?> GetPeriodAsync(GetExpensePeriodRequest request);
    Task<List<ExpensesItemResponse>> GetExpensesInPeriodAsync(GetExpensesInPeriodRequest request);
     List<LookupDTO> GetCategoriesLookUp();
}
