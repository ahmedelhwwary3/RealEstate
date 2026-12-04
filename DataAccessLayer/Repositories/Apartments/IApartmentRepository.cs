using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Apartments.DTOs;

namespace RepositoryLayer.Repositories.Apartments
{
    public interface IApartmentRepository : IRepository< Apartment>
    {
        Task<List<LookupDTO>>  GetBuildingApartmentsLookUpItemsAsync(long buildingId);
        Task<List<ApartmentItemResponse>> SearchApartmentsAsync(SearchApartmentsRequest request);
        bool ExistsByApartmentNumber(string ApartmentNumber,long buildingId );
        Task<GetApartmentByIdResponse?> GetApartmentByIdAsync(long Id);
        Task<GetDetailsResponse?> GetDetailsAsync(long Id);
        Task<List<LookupDTO>> GetAvailableBuildingApartmentsLookUpItemsAsync(long buildingId);
        Task<enIsBlockStatus?> IsBlocked(long Id);
    }
}
