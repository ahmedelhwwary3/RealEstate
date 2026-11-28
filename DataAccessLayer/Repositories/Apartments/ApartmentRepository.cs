using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.Apartments
{
    public class ApartmentRepository : Repository< Apartment>, IApartmentRepository
    {
        public ApartmentRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<List<LookupDTO>> GetBuildingApartmentsLookUpItemsAsync(long buildingId)
        {
            return await Context.Apartments
                .Where(a => a.BuildingId == buildingId)
                .Select(a => new LookupDTO
                {
                    Id = a.ApartmentId,
                    Name = $"الدور {a.FloorNumber} - الشقة {a.ApartmentNumber}"
                })
                .OrderBy(a=>a.Name)
                .ToListAsync();
        }

        public async Task<List<ApartmentItemResponse>> SearchApartmentsAsync(SearchApartmentsRequest request)
        { 
            var query = Context.Apartments.Where(a =>
            (request.ApartmentConstructionStatus == null ||
            a.ConstructionStatus == request.ApartmentConstructionStatus) 
            &&
            (request.BuildingId == null || a.BuildingId == request.BuildingId) 
            &&
            (string.IsNullOrEmpty(request.Search) 
            || a.FloorNumber.ToString().Contains(request.Search)
            || a.ApartmentNumber.Contains(request.Search) ||
            a.Building.BuildingName.Contains(request.Search)) 
            &&
            (request.BlockStatus==null||a.BlockStatus==request.BlockStatus)
            &&
            (request.IsActive == null || a.IsActive == request.IsActive)
            );

            return await query.Select(a => new ApartmentItemResponse
            {
                ApartmentNumber = a.ApartmentNumber,
                Area = a.Area,
                CreatedAt = a.CreatedAt,
                BathroomsCount = a.BathroomsCount,
                IsActive = a.IsActive,
                BlockReason = a.BlockReason,
                ApartmentBlockStatus = a.BlockStatus,
                BuildingId = a.BuildingId,
                ApartmentFinishingType = a.FinishingType,
                ApartmentConstructionStatus = a.ConstructionStatus,
                FloorNumber = a.FloorNumber,
                RoomsCount = a.RoomsCount,
                ApartmentId=a.ApartmentId,
                BuildingName=a.Building.BuildingName
            })
                .OrderBy(a => a.CreatedAt)
                .ToListAsync();
        }
    }
}
