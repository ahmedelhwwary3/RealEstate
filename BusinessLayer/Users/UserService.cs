using BusinessLayer.ActivityLogs;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Users.DTOs;
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.Users;
using System.Text.RegularExpressions;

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

    public async Task<IsSuccessResponse> AddAsync(AddUserRequest request)
    { 
        if (request.Password != request.ConfirmPassword)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "كلمتا السر غير متطابقتان."
            };

        bool isUniqueUserName = await _repo.IsUniqueUserNameAsync(request.UserName);
        if (!isUniqueUserName)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "اسم المستخدم موجود بالفعل."
            };

        if ( string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(request.ConfirmPassword) )
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "كلمة السر غير صحيحة.يجب أن تكون 6 أحرف على الأقل."
            };
        }

        bool isValidPassword = Regex.IsMatch(request.Password, @"^.{6,}$");
        if (!isValidPassword)

            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "كلمة السر غير صحيحة.يجب أن تكون 6 أحرف على الأقل."
            };

        var user = new User
        {
            CreatedAt = DateTime.UtcNow,
            FullName = request.FullName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            UserType = request.UserType,
            Username = request.UserName,
            Status = enRecordStatus.Active
        };
        user.ActivityLogs.Add(new ActivityLog
        {
            ActionType=enActivityLogActionType.CreateUser,
            CreatedAt=DateTime.UtcNow,
            Description="تم إاضافة المستخدم بنجاح.",
            EntityId=user.UserId,
            EntityType=  "المستخدم" 
        });

        await _repo.AddAsync(user);
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم إضافة المستخدم بنجاح."
        };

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

    public async Task<IsSuccessResponse> ChangePasswordAsync(ChangeUserPasswordRequest request)
    {
        var userToUpdate = await _repo.FindAsync(request.UserId);
        var loggedUser = await _repo.FindAsync(request.LoggedUserId);

        if (loggedUser.UserType != enUserType.Administrator 
            && string.IsNullOrEmpty(request.CurrentPassword))
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المستخدم غير المدير يجب أن يدخل كلمة السر الحالية."
            };

        if (userToUpdate == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المستخدم غير موجود أو ربما تم حذفه بالفعل."
            };

        if (request.NewPassword != request.ConfirmPassword)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "كلمتا السر غير متطابقتان."
            };

        bool isCorrectPassword = BCrypt.Net.BCrypt.Verify(request.CurrentPassword,userToUpdate.PasswordHash);
        if( !isCorrectPassword) 
            return new IsSuccessResponse
        {
            IsSuccess = false,
            Message = "كلمة السر غير صحيحة."
        };

        if (string.IsNullOrEmpty(request.NewPassword) || string.IsNullOrEmpty(request.ConfirmPassword))
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "كلمة السر غير صحيحة.يجب أن تكون 6 أحرف على الأقل."
            };
        }

        bool isValidPassword = Regex.IsMatch(request.NewPassword, @"^.{6,}$");
        if (!isValidPassword)

            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "كلمة السر غير صحيحة.يجب أن تكون 6 أحرف على الأقل."
            };

        userToUpdate.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
       int rowsAffected= await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تغيير كلمة السر بنجاح."
        };
    }

    public async Task<IsSuccessResponse> DeleteIfNotLoggedAdminAsync(long userToDeleteId,long loggedAdminId)
    {
        var user = await _repo.FindAsync(userToDeleteId);
         
        if(userToDeleteId==loggedAdminId)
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

        bool isOnlySystemAdmin = await _repo.IsTheOnlySystemAdminAsync(userToDeleteId);
        if (isOnlySystemAdmin)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "لا يمكن حذف الحساب الوحيد المدير للنظام."
            };
         
        //Soft delete
        user.Status = enRecordStatus.Deleted;
        int rowsAffected= await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم حذف المستخدم بنجاح."
        };
    }

    public async Task<GetUserById?> GetByIdAsync(long userId)
    {
        return await _repo.GetByIdAsync(userId);
    }

    public async Task<string?> GetUserNameByIdAsync(long userId)
    {
        return await _repo.GetUserNameByIdAsync(userId);
    }

    public async Task<bool> IsTheOnlySystemAdminAsync(long userId)
    {
        return await _repo.IsTheOnlySystemAdminAsync(userId);
    }

    public async Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request)
    {
        return await _repo.SearchUsersAsync(request);
    }

    public async Task<IsSuccessResponse> UpdateAsync(UpdateUserRequest request)
    {
        var user = await _repo.FindAsync(request.UserId);
        if (user == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المستخدم غير موجود."
            }; 
           
        bool isOnlySystemAdmin = await _repo.IsTheOnlySystemAdminAsync(request.UserId);

        if(isOnlySystemAdmin&&(!request.IsActive))
            return new IsSuccessResponse
        {
            IsSuccess = false,
            Message = "لايمكن تعطيل المستخدم الوحيد المدير للنظام."
        };

        if (isOnlySystemAdmin && (request.UserType==enUserType.Employee))
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "لايمكن إزالة صلاحية المدير الوحيد للنظام."
            };

        user.Status = request.IsActive ? enRecordStatus.Active : enRecordStatus.Inactive;
        user.FullName = request.FullName;
        user.UserType = request.UserType; 
        user.ActivityLogs.Add(new ActivityLog
        {
            ActionType = enActivityLogActionType.UpdateUser,
            CreatedAt = DateTime.UtcNow,
            Description = "تم تعديل المستخدم بنجاح.",
            EntityId = user.UserId,
            EntityType = "المستخدم"
        });
        int rowsAffected= await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تعديل المستخدم بنجاح."
        };
    }
}
