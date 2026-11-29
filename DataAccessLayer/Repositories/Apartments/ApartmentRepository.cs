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

        public bool IsUniqueByApartmentNumber(string ApartmentNumber, long buildingId)
        {
            var exists = !Context.Apartments
                .Where(a => a.ApartmentNumber == ApartmentNumber && a.BuildingId == buildingId)
                .Any();
            return exists;
        }

        public async Task<GetApartmentByIdResponse?> GetApartmentByIdAsync(long Id)
        {
            return await Context.Apartments
                .Where(a => a.ApartmentId == Id)
                .Select(a => new GetApartmentByIdResponse
                {
                    Area = a.Area,
                    IsActive = a.IsActive,
                    BuildingId = a.BuildingId,
                    ConstructionStatus = a.ConstructionStatus,
                    FinishingType = a.FinishingType,
                    ApartmentNumber=a.ApartmentNumber,
                    BathroomCounts=a.BathroomsCount,
                    FloorNumber=a.FloorNumber,
                    Notes=a.Notes,
                    RoomsCount=a.RoomsCount,
                    UserId=a.CreatedBy
                }).SingleOrDefaultAsync();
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
            &&
            (request.FinishingType == null || a.FinishingType == request.FinishingType)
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
