using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.OtherIncomeCategories
{
    public class OtherIncomeCategoryRepository : Repository<OtherIncomeCategory>, IOtherIncomeCategoryRepository
    {
        public OtherIncomeCategoryRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
