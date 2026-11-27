using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Buildings.DTOs;

namespace BusinessLayer.Building;

public interface IBuildingService
{
    Task<List<LookupDTO>> GetBuildingsLookUpAsync();
    Task<List<BuildingItemResponse>> GetBuildingsAsync(GetBuildingsRequest request);
}
