using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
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
                }).ToListAsync();
        }
    }
}
