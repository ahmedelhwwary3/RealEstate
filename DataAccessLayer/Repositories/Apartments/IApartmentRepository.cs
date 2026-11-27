using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.Apartments
{
    public interface IApartmentRepository : IRepository< Apartment>
    {
        Task<List<LookupDTO>>  GetBuildingApartmentsLookUpItemsAsync(long buildingId);
    }
}
