using DataAccessLayer;
using DataAccessLayer.Entities;
using RepositoryLayer.Repositories.Expenses;

namespace RepositoryLayer.Repositories.ExpenseCategories
{
    public class ExpenseCategoryRepository : Repository<ExpenseCategory>, IExpenseCategoryRepository
    {
        public ExpenseCategoryRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
