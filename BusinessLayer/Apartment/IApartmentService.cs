using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;

namespace BusinessLayer.Apartment;

public interface IApartmentService
{
    List<LookupDTO> GetAvailableApartmentsLookUpItems(long buildingId);
    List<LookupDTO> GetBlockedApartmentsLookUpItems(long buildingId,long personId);
    List<LookupDTO> GetBuildingApartmentsLookUpItems(long? buildingId=null);
    List<ApartmentItemResponse> SearchApartments(SearchApartmentsRequest request);
    IsSuccessResponse ChangeActivityStatusById(long Id);
    IsSuccessResponse DeleteById(long Id,long userId);
    GetApartmentByIdResponse? GetApartmentById(long Id);
    IsSuccessAddResponse Add(AddApartmentRequest request);
    IsSuccessResponse Update(UpdateApartmentRequest request);
    IsSuccessResponse IsUniqueByApartmentNumber(string ApartmentNumber,long buildingId,long? _apartmentId=null);
    GetDetailsResponse? GetDetails(long Id);
    GetAllocationTypeResponse? GetAllocationType(long apartmentId);
    decimal? GetArea(long apartmentId);
}
