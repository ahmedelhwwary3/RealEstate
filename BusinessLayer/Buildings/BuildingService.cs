using RepositoryLayer.Repositories.Buildings;

namespace BusinessLayer.Buildings;

public class BuildingService : IBuildingService
{
    private readonly IBuildingRepository _repo;

    public BuildingService(IBuildingRepository repo)
    {
        _repo = repo;
    }
}
