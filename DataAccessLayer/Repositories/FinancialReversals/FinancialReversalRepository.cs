using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.FinancialReversals
{
    public class FinancialReversalRepository : Repository<FinancialReversal>, IFinancialReversalRepository
    {
        public FinancialReversalRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
