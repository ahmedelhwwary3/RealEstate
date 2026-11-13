using RepositoryLayer.Repositories.Floors;

namespace BusinessLayer.Floors;

public class FloorService : IFloorService
{
    private readonly IFloorRepository _repo;

    public FloorService(IFloorRepository repo)
    {
        _repo = repo;
    }
}
