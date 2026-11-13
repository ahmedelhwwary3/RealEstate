using RepositoryLayer.Repositories.ActivityLogs;

namespace BusinessLayer.ActivityLogs;

public class ActivityLogService : IActivityLogService
{
    private readonly IActivityLogRepository _repo;

    public ActivityLogService(IActivityLogRepository repo)
    {
        _repo = repo;
    }
}
