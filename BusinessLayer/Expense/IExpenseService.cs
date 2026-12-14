using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;

namespace BusinessLayer.Expense;

public interface IExpenseService
{
    GetPeriodResponse? GetPeriod(GetExpensePeriodRequest request);
    List<ExpensesItemResponse> SearchExpensesInPeriod(SearchExpensesInPeriodRequest request);
    GetExpenseResponse? GetExpenseById(long Id);
    IsSuccessAddResponse Add(AddExpenseRequest request);
    IsSuccessAddResponse Update(UpdateExpenseRequest request);
    IsSuccessResponse DeleteById(long Id);
}
