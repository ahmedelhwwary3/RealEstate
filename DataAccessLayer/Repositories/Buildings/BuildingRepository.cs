using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Buildings.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.Buildings
{
    public class BuildingRepository : Repository< Building>, IBuildingRepository
    {
        public BuildingRepository(RealEstateDbContext context) : base(context) { }

        public async Task<GetBuildingByIdResponse?> GetBuildingByIdAsync(long Id)
        {
            return await Context.Buildings
                .Where(b => b.BuildingId == Id)
                .Select(b => new GetBuildingByIdResponse
                {
                    Address = b.Address,
                    IsActive = b.IsActive,
                    BuildingName = b.BuildingName,
                    ConstructionStatus = b.ConstructionStatus,
                    ConstructionDate=b.ConstructionDate,
                    Notes=b.Notes
                }).SingleOrDefaultAsync();
        }

        public async Task<List<BuildingItemResponse>> SearchBuildingsAsync(SearchBuildingsRequest request)
        {
            var query = Context.Buildings.Where(b =>
                    (request.IsActive == null || b.IsActive == request.IsActive) &&
                    (string.IsNullOrEmpty(request.BuildingName) || b.BuildingName.Contains(request.BuildingName)) &&
                     (request.ConstructionStatus == null || b.ConstructionStatus == request.ConstructionStatus));

            return await query.Select(b => new BuildingItemResponse
            {
                Address = b.Address,
                BuildingName = b.BuildingName,
                BuildingConstructionStatus = b.ConstructionStatus,
                IsActive = b.IsActive,
                ApartmentsCount = b.Apartments.Count(),
                BuildingId = b.BuildingId,
                MaterialIssuesCount = b.MaterialIssues.Count(),
                ExpensesAmount = b.Expenses.Select(e => e.Amount).Sum(),
                ConstructionDate = b.ConstructionDate
            })
                .OrderBy(b=>b.ConstructionDate).ThenBy(b=>b.BuildingName)
                .ToListAsync();
        }

        public async Task<List<LookupDTO>> GetBuildingsLookUpAsync()
        {
            return await Context.Buildings.Select(b => new LookupDTO
            {
                Id = b.BuildingId,
                Name = b.BuildingName
            })
                .OrderBy(b=>b.Name)
                .ToListAsync();
        }
    }
}
