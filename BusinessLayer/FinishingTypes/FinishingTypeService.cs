using RepositoryLayer.Repositories.FinishingTypes;

namespace BusinessLayer.FinishingTypes;

public class FinishingTypeService : IFinishingTypeService
{
    private readonly IFinishingTypeRepository _repo;

    public FinishingTypeService(IFinishingTypeRepository repo)
    {
        _repo = repo;
    }
}
