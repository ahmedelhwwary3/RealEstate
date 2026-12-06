using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.Expenses
{
    public class ExpenseRepository : Repository<Expense>, IExpenseRepository
    {
        public ExpenseRepository(RealEstateDbContext context) : base(context)
        {
        }

        public Task<GetExpenseResponse?> GetExpenseByIdAsync(long Id)
        {
            return Context.Expenses
                .AsNoTracking()
                .Where(e => e.ExpenseId == Id)
                .Select(e => new GetExpenseResponse
                {
                    Amount = e.Amount,
                    ApartmentId = e.ApartmentId,
                    BuidlingId = e.BuildingId,
                    Category = e.Category,
                    Description = e.Description,
                    ExpenseDate = e.ExpenseDate
                }).SingleOrDefaultAsync();
        }

        public async Task<List<ExpensesItemResponse>> SearchExpensesInPeriodAsync(SearchExpensesInPeriodRequest request)
        {
            var query = Context.Expenses
                .AsNoTracking()
                .Where(e =>
                (request.BuildingId == null || e.BuildingId == request.BuildingId) &&
                (request.Category == null || e.Category == request.Category) &&
               (string.IsNullOrEmpty(request.SearchText) ||
               e.Apartment.ApartmentNumber.Contains(request.SearchText)||
               e.Apartment.FloorNumber.ToString().Contains(request.SearchText)) &&
               e.ExpenseDate >= request.MinDate && e.ExpenseDate <= request.MaxDate);

            return await query.Select(e => new ExpensesItemResponse
            {
                ApartmentId = e.ApartmentId,
                BuildingId = e.BuildingId,
                ExpenseId = e.ExpenseId,

                BuildingName = e.Building.BuildingName,
                ApartmentNumber=e.Apartment.ApartmentNumber,
                FloorNumber=e.Apartment.FloorNumber,
                ExpenseDate = e.ExpenseDate,
                ExpenseCategory = e.Category,
                Amount = e.Amount,
                Description = e.Description

            })
                .OrderBy(e=>e.BuildingName)
                .ThenBy(e=>e.ExpenseCategory)
                .ThenBy(e=>e.ExpenseDate)
                .ToListAsync();
        }

        public async Task<GetPeriodResponse?> GetPeriodAsync(GetExpensePeriodRequest request)
        {
            var query = Context.Expenses
                .AsNoTracking()
                .Where(e =>
                (request.BuildingId == null || e.BuildingId == request.BuildingId) &&
               (string.IsNullOrEmpty(request.SearchText) ||
               e.Building.BuildingName.Contains(request.SearchText) ||
               e.Apartment.ApartmentNumber.Contains(request.SearchText)));

            return await query.Select(e => new GetPeriodResponse
            {
                MaxDate = query.Select(e => e.ExpenseDate).Max(),
                MinDate = query.Select(e => e.ExpenseDate).Min()
            }).FirstOrDefaultAsync();
        }
    }
}
