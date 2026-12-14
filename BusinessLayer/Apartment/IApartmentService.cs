using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;

namespace BusinessLayer.Apartment;

public interface IApartmentService
{
    Task<List<LookupDTO>> GetAvailableApartmentsLookUpItemsAsync(long buildingId);
    Task<List<LookupDTO>> GetBlockedApartmentsLookUpItemsAsync(long buildingId,long personId);
    Task<List<LookupDTO>> GetBuildingApartmentsLookUpItemsAsync(long buildingId);
    Task<List<ApartmentItemResponse>> SearchApartmentsAsync(SearchApartmentsRequest request);
    Task<IsSuccessResponse> ChangeActivityStatusByIdAsync(long Id);
    Task<IsSuccessResponse> DeleteByIdAsync(long Id); 
    Task<GetApartmentByIdResponse?> GetApartmentByIdAsync(long Id);
    Task<IsSuccessAddResponse> AddAsync(AddApartmentRequest request);
    Task<IsSuccessResponse> UpdateAsync(UpdateApartmentRequest request);
    IsSuccessResponse IsUniqueByApartmentNumber(string ApartmentNumber,long buildingId,long? _apartmentId=null);
    Task<GetDetailsResponse?> GetDetailsAsync(long Id); 
    Task<GetAllocationTypeResponse?> GetAllocationTypeAsync(long apartmentId);
}
