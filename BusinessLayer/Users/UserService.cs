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

    public async Task<IsSuccessResponse> ChangeActivityStatusAsync(long userId)
    {
        var user = await _repo.FindAsync(userId);
        if (user == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المستخدم غير موجود أو ربما تم حذفه بالفعل."
            };

        if (user .Status==enRecordStatus.Deleted)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المستخدم غير موجود أو ربما تم حذفه بالفعل."
            };

        bool isActive = user.Status == enRecordStatus.Active;
        string newStatus = isActive ? "تعطيل" : "تنشيط";
        user.Status = isActive ? enRecordStatus.Inactive : enRecordStatus.Active;
       int rowsAffected= await _repo.SaveChangesAsync();
        return new IsSuccessResponse { IsSuccess = true, Message = $"تم {newStatus} المستخدم بنجاح." };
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

    public async Task<bool> IsTheOnlySystemAdminAsync(long userId)
    {
        return await _repo.IsTheOnlySystemAdminAsync(userId);
    }

    public async Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request)
    {
        return await _repo.SearchUsersAsync(request);
    }
}
