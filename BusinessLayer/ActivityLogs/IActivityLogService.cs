namespace BusinessLayer.ActivityLogs;

public interface IActivityLogService
{
    Task LogUserLoginAsync(long userId);
}
