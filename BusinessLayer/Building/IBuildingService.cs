using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Buildings.DTOs;

namespace BusinessLayer.Building;

public interface IBuildingService
{
    Task<List<LookupDTO>> GetBuildingsLookUpAsync();
    Task<List<BuildingItemResponse>> SearchBuildingsAsync(SearchBuildingsRequest request);
    Task<GetBuildingByIdResponse?> GetBuildingByIdAsync(long Id);
    Task<IsSuccessAddResponse> AddAsync(AddBuildingRequest request);
    Task<IsSuccessResponse> UpdateAsync(UpdateBuildingRequest request);
    Task<IsSuccessResponse> DeleteByIdAsync(long Id);
    Task<IsSuccessResponse> ChangeActivityStatusByIdAsync(long Id);
    Task<GetBuildingDetailsResponse?> GetDetailsAsync(long Id);
}
