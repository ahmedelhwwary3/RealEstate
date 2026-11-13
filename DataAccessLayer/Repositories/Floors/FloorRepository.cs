using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.Floors
{
    public class FloorRepository : Repository<Floor>, IFloorRepository
    {
        public FloorRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
