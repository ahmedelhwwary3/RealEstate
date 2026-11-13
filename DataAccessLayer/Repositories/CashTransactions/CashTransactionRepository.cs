using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.CashTransactions
{
    public class CashTransactionRepository : Repository<CashTransaction>, ICashTransactionRepository
    {
        public CashTransactionRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
