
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

    public IsSuccessAddResponse Add(AddExpenseRequest request)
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

        _repo.Add(expense);
        int rowsAffected =_repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id=expense.ExpenseId,
            IsSuccess=true,
            Message="تم إضافة المصروف بنجاح."
        };
    }

    public IsSuccessAddResponse Update(UpdateExpenseRequest request)
    {
        if (request.Amount <= 0)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "يجب أن يكون المبلغ أكبر من صفر."
            };

        var expense = _repo.Find(request.ExpenseId);
        expense.Amount = request.Amount;
        expense.ApartmentId = request.ApartmentId;
        expense.ModifiedAt = DateTime.UtcNow;
        expense.ModifiedBy = request.UserId;
        expense.Description = request.Description;
        expense.BuildingId = request.BuidlingId;
        expense.Category = request.Category;
        expense.ExpenseDate = request.ExpenseDate;
         
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            Id = expense.ExpenseId,
            IsSuccess = true,
            Message = "تم تعديل المصروف بنجاح."
        }; 
    }

    public GetExpenseResponse? GetExpenseById(long Id)
    {
        return _repo.GetExpenseById(Id);
    }

    public List<ExpensesItemResponse> SearchExpensesInPeriod(SearchExpensesInPeriodRequest request)
    {
        return _repo.SearchExpensesInPeriod(request);
    }

    public GetPeriodResponse? GetPeriod(GetExpensePeriodRequest request)
    {
        return _repo.GetPeriod(request);
    }

    public IsSuccessResponse DeleteById(long Id)
    {
        try
        {
            _repo.Delete(Id);
            int rowsAffected = _repo.SaveChanges();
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
