using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.Buildings
{
    public class BuildingRepository : Repository<DataAccessLayer.Entities.Building>, IBuildingRepository
    {
        public BuildingRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
