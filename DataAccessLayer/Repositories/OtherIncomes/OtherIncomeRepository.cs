using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.OtherIncomes
{
    public class OtherIncomeRepository : Repository<OtherIncome>, IOtherIncomeRepository
    {
        public OtherIncomeRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
