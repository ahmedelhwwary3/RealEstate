

using DataAccessLayer.Repositories.MaterialIssues;

namespace BusinessLayer.MaterialIssue;

public class MaterialIssueService : IMaterialIssueService
{
    private readonly IMaterialIssueRepository _repo;

    public MaterialIssueService(IMaterialIssueRepository repo)
    {
        _repo = repo;
    }
}
