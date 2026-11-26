using DataAccessLayer.DTOs; 

namespace BusinessLayer.Building;

public interface IBuildingService
{
    Task<List<LookupDTO>> GetBuildingsLookUpAsync(); 
}
