using RepositoryLayer.Repositories.MaterialIssues;

namespace BusinessLayer.MaterialIssues;

public class MaterialIssueService : IMaterialIssueService
{
    private readonly IMaterialIssueRepository _repo;

    public MaterialIssueService(IMaterialIssueRepository repo)
    {
        _repo = repo;
    }
}
