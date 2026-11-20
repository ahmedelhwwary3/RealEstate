 
using RepositoryLayer.Repositories.Buildings;

namespace BusinessLayer.Building;

public class BuildingService : IBuildingService
{
    private readonly IBuildingRepository _repo;

    public BuildingService(IBuildingRepository repo)
    {
        _repo = repo;
    }
}
