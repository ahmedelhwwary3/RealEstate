using DataAccessLayer.Entities;
using RepositoryLayer.Repositories.ActivityLogs;
using DataAccessLayer.Enums;

namespace BusinessLayer.ActivityLogs;

public class ActivityLogService : IActivityLogService
{
    private readonly IActivityLogRepository _repo;

    public ActivityLogService(IActivityLogRepository repo)
    {
        _repo = repo;
    }

    public async Task LogUserLoginAsync(long userId)
    {
        var log = new ActivityLog
        {
            ActionType= enActivityLogActionType.Login,
            CreatedAt=DateTime.UtcNow,
            EntityType="المستخدم",
            Description="تم تسجيل الدخول بنجاح",
            UserId= userId,
            EntityId=userId 
        };
        await _repo.AddAsync(log);
       int rowsAffected= await _repo.SaveChangesAsync(); 
    }
}
