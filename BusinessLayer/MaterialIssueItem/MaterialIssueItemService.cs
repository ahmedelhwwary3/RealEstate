 
using RepositoryLayer.Repositories.MaterialIssueItems;

namespace BusinessLayer.MaterialIssueItem;

public class MaterialIssueItemService : IMaterialIssueItemService
{
    private readonly IMaterialIssueItemRepository _repo;

    public MaterialIssueItemService(IMaterialIssueItemRepository repo)
    {
        _repo = repo;
    }
}
