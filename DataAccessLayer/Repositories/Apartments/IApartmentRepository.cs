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
        List<LookupDTO>  GetBuildingApartmentsLookUpItems(long? buildingId=null);
        List<ApartmentItemResponse> SearchApartments(SearchApartmentsRequest request);
        bool ExistsInBuilidingByApartmentNumber(string ApartmentNumber,long buildingId );
        GetApartmentByIdResponse? GetApartmentById(long Id);
        GetDetailsResponse? GetDetails(long Id);
        List<LookupDTO> GetAvailableApartmentsLookUpItems(long buildingId);
        enIsBlockStatus? IsBlocked(long Id);
        List<LookupDTO> GetUnpaidContractApartmentsLookUpItems(long buildingId,long personId);

        GetAllocationTypeResponse? GetAllocationType(long apartmentId);
        decimal? GetArea(long apartmentId);
    }
}
