using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Apartments.Enum;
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
                .AsNoTracking()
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
            var query = Context.Buildings
                   .AsNoTracking()
                   .Where(b =>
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
            return await Context.Buildings
                .AsNoTracking()
                .OrderBy(b => b.BuildingName)
                .Select(b => new LookupDTO
                {
                    Id = b.BuildingId,
                    Name = b.BuildingName
                }) 
                .ToListAsync();
        }

        public async Task<GetBuildingDetailsResponse?> GetDetailsAsync(long Id)
        {
            var query = Context.Buildings
                .AsNoTracking()
                .Where(b => b.BuildingId == Id);
            return await query.Select(b => new GetBuildingDetailsResponse
            {
                Address = b.Address, 
                Notes = b.Notes,
                TotalExpenses = b.Expenses.Sum(e => (decimal?)e.Amount) ?? 0,
                ConstructionStatus = b.ConstructionStatus,
                ConstructionDate = b.ConstructionDate,
                BuildingName = b.BuildingName,
                IsActive = b.IsActive,
                MaterialIssuesCount = b.MaterialIssues.Count(),

                FloorsCount = (byte)b.Apartments
                    .Select(a => a.FloorNumber)
                    .Distinct()
                    .Count(),

                Apartments=b.Apartments.Select(a=>new BuildingApartementItemResponse
                {
                    Area=a.Area,
                    ApartmentNumber=a.ApartmentNumber,  
                    IsActive=a.IsActive,
                    ApartmentId=a.ApartmentId,
                    BathroomsCount=a.BathroomsCount, 
                    BlockStatus= a.IsActive ? enBlockStatus.Inactive
                                          : a.RentalContracts.Any(r => r.ReturnDate != null) ? enBlockStatus.Rent
                                          : a.SalesContract != null ? enBlockStatus.Sale : enBlockStatus.None,
                    ConstructionStatus =a.ConstructionStatus,
                    FinishingType=a.FinishingType,
                    RoomsCount=a.RoomsCount 
                }).ToList()
            }).SingleOrDefaultAsync();
        }
    }
}
