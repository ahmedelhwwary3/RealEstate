using BusinessLayer.ActivityLogs;
using DataAccessLayer.Repositories.Users.DTOs;
using RepositoryLayer.Repositories.Users;

namespace BusinessLayer.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;
    private readonly IActivityLogService _activityLogService;
    public UserService(
        IUserRepository repo, 
        IActivityLogService activityLogService)
    {
        _repo = repo;
        _activityLogService = activityLogService;
    }

    public async Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request)
    {
        return await _repo.SearchUsersAsync(request);
    }
}
