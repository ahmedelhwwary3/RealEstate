
using Azure.Core;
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

    public async Task<IsSuccessAddResponse> AddAsync(AddExpenseRequest request)
    {
        if (request.Amount <= 0)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "يجب أن يكون المبلغ أكبر من صفر."
            };

        var expense = new DataAccessLayer.Entities.Expense
        {
            Amount = request.Amount,
            ApartmentId = request.ApartmentId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = request.UserId,
            Description = request.Description,
            BuildingId = request.BuidlingId,
            Category = request.Category,
            ExpenseDate = request.ExpenseDate
        };

        await _repo.AddAsync(expense);
        int rowsAffected =await _repo.SaveChangesAsync();
        return new IsSuccessAddResponse
        {
            Id=expense.ExpenseId,
            IsSuccess=true,
            Message="تم إضافة المصروف بنجاح."
        };
    }

    public async Task<IsSuccessAddResponse> UpdateAsync(UpdateExpenseRequest request)
    {
        if (request.Amount <= 0)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "يجب أن يكون المبلغ أكبر من صفر."
            };

        var expense = await _repo.FindAsync(request.ExpenseId);
        expense.Amount = request.Amount;
        expense.ApartmentId = request.ApartmentId;
        expense.ModifiedAt = DateTime.UtcNow;
        expense.ModifiedBy = request.UserId;
        expense.Description = request.Description;
        expense.BuildingId = request.BuidlingId;
        expense.Category = request.Category;
        expense.ExpenseDate = request.ExpenseDate;
         
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessAddResponse
        {
            Id = expense.ExpenseId,
            IsSuccess = true,
            Message = "تم تعديل المصروف بنجاح."
        }; 
    }

    public async Task<GetExpenseResponse?> GetExpenseByIdAsync(long Id) 
    {
        return await _repo.GetExpenseByIdAsync(Id); 
    }

    public async Task<List<ExpensesItemResponse>> SearchExpensesInPeriodAsync(SearchExpensesInPeriodRequest request)
    {
        return await _repo.SearchExpensesInPeriodAsync(request);
    }

    public async Task<GetExpensePeriodResponse?> GetPeriodAsync(GetExpensePeriodRequest request)
    {
        return await _repo.GetPeriodAsync(request);
    }

    public async Task<IsSuccessResponse> DeleteByIdAsync(long Id)
    {
        try
        {
            await _repo.DeleteAsync(Id);
            int rowsAffected = await _repo.SaveChangesAsync();
            return new IsSuccessResponse
            {
                IsSuccess = true,
                Message = "تم حذف المصروف بنجاح"
            };
        }
        catch
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف لأن المصروف مرتبط ببيانات أخرى في النظام."
            };
        } 
    }
}
