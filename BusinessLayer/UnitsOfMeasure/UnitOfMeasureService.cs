using RepositoryLayer.Repositories.UnitsOfMeasure;

namespace BusinessLayer.UnitsOfMeasure;

public class UnitOfMeasureService : IUnitOfMeasureService
{
    private readonly IUnitOfMeasureRepository _repo;

    public UnitOfMeasureService(IUnitOfMeasureRepository repo)
    {
        _repo = repo;
    }
}
