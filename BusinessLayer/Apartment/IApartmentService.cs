using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Expenses.DTOs;

namespace BusinessLayer.Apartment;

public interface IApartmentService
{
    Task<List<LookupDTO>> GetBuildingApartmentsLookUpItemsAsync(long buildingId);
    Task<List<ApartmentItemResponse>> SearchApartmentsAsync(SearchApartmentsRequest request);
    Task<IsSuccessResponse> ChangeActivityStatusByIdAsync(long Id);
    Task<IsSuccessResponse> DeleteByIdAsync(long Id);
}
