using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;

namespace BusinessLayer.Expense;

public interface IExpenseService
{
    Task<GetExpensePeriodResponse?> GetPeriodAsync(GetExpensePeriodRequest request);
    Task<List<ExpensesItemResponse>> SearchExpensesInPeriodAsync(SearchExpensesInPeriodRequest request);
     List<LookupDTO> GetCategoriesLookUp();
    Task<GetExpenseResponse?> GetExpenseByIdAsync(long Id);
    Task<IsSuccessAddResponse> AddAsync(AddExpenseRequest request); 
    Task<IsSuccessAddResponse> UpdateAsync(UpdateExpenseRequest request);
    Task<IsSuccessResponse> DeleteByIdAsync(long Id);
}
