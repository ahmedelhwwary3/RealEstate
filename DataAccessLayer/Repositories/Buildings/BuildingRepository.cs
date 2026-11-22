using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.Buildings
{
    public class BuildingRepository : Repository< Building>, IBuildingRepository
    {
        public BuildingRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<List<LookupDTO>> GetBuildingsLookUpAsync()
        {
            return await Context.Buildings.Select(b => new LookupDTO
            {
                Id = b.BuildingId,
                Name = b.BuildingName
            }).ToListAsync();
        }
    }
}
