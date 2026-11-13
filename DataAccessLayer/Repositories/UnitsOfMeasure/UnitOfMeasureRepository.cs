using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.UnitsOfMeasure
{
    public class UnitOfMeasureRepository : Repository<UnitOfMeasure>, IUnitOfMeasureRepository
    {
        public UnitOfMeasureRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
