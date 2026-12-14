using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Apartments.Enum;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;

namespace RepositoryLayer.Repositories.Apartments
{
    public interface IApartmentRepository : IRepository< Apartment>
    {
        Task<List<LookupDTO>>  GetBuildingApartmentsLookUpItemsAsync(long buildingId);
        Task<List<ApartmentItemResponse>> SearchApartmentsAsync(SearchApartmentsRequest request);
        bool ExistsByApartmentNumber(string ApartmentNumber,long buildingId );
        Task<GetApartmentByIdResponse?> GetApartmentByIdAsync(long Id);
        Task<GetDetailsResponse?> GetDetailsAsync(long Id);
        Task<List<LookupDTO>> GetAvailableApartmentsLookUpItemsAsync(long buildingId);
        Task<enIsBlockStatus?> IsBlocked(long Id); 
        Task<List<LookupDTO>> GetUnpaidContractApartmentsLookUpItemsAsync(long buildingId,long personId);

        Task<GetAllocationTypeResponse?> GetAllocationTypeAsync(long apartmentId);
    }
}
