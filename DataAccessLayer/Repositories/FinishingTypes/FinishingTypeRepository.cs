using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.FinishingTypes
{
    public class FinishingTypeRepository : Repository<FinishingType>, IFinishingTypeRepository
    {
        public FinishingTypeRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
