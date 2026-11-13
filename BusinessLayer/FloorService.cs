
using RepositoryLayer.Repositories.Floors;

namespace ServiceLayer.Floors;

public class FloorService : IFloorService
{
    private readonly IFloorRepository _repo;

    public FloorService(IFloorRepository repo)
    {
        _repo = repo;
    }
}
