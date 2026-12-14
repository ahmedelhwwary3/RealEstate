using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Buildings.DTOs;

namespace RepositoryLayer.Repositories.Buildings
{
    public interface IBuildingRepository : IRepository< Building>
    {
        List<LookupDTO> GetBuildingsLookUp();
        List<BuildingItemResponse> SearchBuildings(SearchBuildingsRequest request);
        GetBuildingByIdResponse? GetBuildingById(long Id);
        GetBuildingDetailsResponse? GetDetails(long Id);
    }
}
