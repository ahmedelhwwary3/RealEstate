using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.Expenses
{
    public interface IExpenseRepository : IRepository<DataAccessLayer.Entities.Expense>
    {
    }
}
