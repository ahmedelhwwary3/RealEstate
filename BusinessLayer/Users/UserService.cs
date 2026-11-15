using BusinessLayer.ActivityLogs;
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Users.DTOs;
using RepositoryLayer.Repositories.Users;
using RepositoryLayer.Enums;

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

    public async Task<IsSuccessResponse> DeleteIfNotLoggedAdminAsync(long userToDeleteId,long adminId)
    {
        var user = await _repo.FindAsync(userToDeleteId);
         
        if(userToDeleteId==adminId)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "لا يمكن حذف الحساب الحالي المسجل دخوله إلى النظام."
            };

        if (user == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المستخدم غير موجود أو ربما تم حذفه بالفعل."
            };

        //Soft delete
        user.Status = enRecordStatus.Deleted;
        await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم حذف المستخدم بنجاح."
        };
    }

    public async Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request)
    {
        return await _repo.SearchUsersAsync(request);
    }
}
