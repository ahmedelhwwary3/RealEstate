
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Reports.DTOs;
using RepositoryLayer.Repositories.Buildings;

namespace BusinessLayer.Building;

public class BuildingService : IBuildingService
{
    private readonly IBuildingRepository _repo;

    public BuildingService(IBuildingRepository repo)
    {
        _repo = repo;
    }
     
    public async Task<List<LookupDTO>> GetBuildingsLookUpAsync()
    {
        return await _repo.GetBuildingsLookUpAsync();
    }
}
