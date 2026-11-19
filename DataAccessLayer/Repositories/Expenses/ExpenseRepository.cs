using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.Expenses
{
    public class ExpenseRepository : Repository<DataAccessLayer.Entities.Expense>, IExpenseRepository
    {
        public ExpenseRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
