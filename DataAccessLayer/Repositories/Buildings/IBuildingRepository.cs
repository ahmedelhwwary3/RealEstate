using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Buildings.DTOs;

namespace RepositoryLayer.Repositories.Buildings
{
    public interface IBuildingRepository : IRepository< Building>
    {
        Task<List<LookupDTO>> GetBuildingsLookUpAsync();
        Task<List<BuildingItemResponse>> SearchBuildingsAsync(SearchBuildingsRequest request);
        Task<GetBuildingByIdResponse?> GetBuildingByIdAsync(long Id);
        Task<GetBuildingDetailsResponse?> GetDetailsAsync(long Id);
    }
}
