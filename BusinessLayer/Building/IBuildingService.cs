using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Buildings.DTOs;

namespace BusinessLayer.Building;

public interface IBuildingService
{
    List<LookupDTO> GetBuildingsLookUp();
    List<BuildingItemResponse> SearchBuildings(SearchBuildingsRequest request);
    GetBuildingByIdResponse? GetBuildingById(long Id);
    IsSuccessAddResponse Add(AddBuildingRequest request);
    IsSuccessResponse Update(UpdateBuildingRequest request);
    IsSuccessResponse DeleteById(long Id,long userId);
    IsSuccessResponse ChangeActivityStatusById(long Id);
    GetBuildingDetailsResponse? GetDetails(long Id);
    byte? GetFloorsCount(long buildingId);
}
