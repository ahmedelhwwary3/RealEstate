using BusinessLayer.ActivityLogs;
using DataAccessLayer.Repositories.Users.DTOs;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;
using RepositoryLayer.Repositories.Buildings;
using RepositoryLayer.Repositories.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Authentication
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IActivityLogService _activityLogService;
        private readonly IUserRepository _repo;

        public AuthenticationService(IUserRepository repo, IActivityLogService activityLogService)
        {
            _repo = repo;
            _activityLogService = activityLogService;
        }
        public async Task<bool> IsServerAvailableAsync()
        {
            try
            {
                return await _repo.CanConnectAsync();
            }
            catch
            {
                return false;
            }
        }

        public async Task<LoginUserResponse> LoginAsync(LoginUserRequest request)
        {
            var user = await _repo.GetByUserNameAsync(request.UserName);
            if (user == null)
                return new LoginUserResponse { IsSuccess = false, Message = "اسم المستخدم أو كلمة المرور غير صحيحة" };

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!isPasswordValid)
                return new LoginUserResponse { IsSuccess = false, Message = "اسم المستخدم أو كلمة المرور غير صحيحة" };

            // deleted user will be not found, so we only need to check if the user is active or not
            if (user.Status==enRecordStatus.Inactive) 
                return new LoginUserResponse { IsSuccess = false, Message = "الحساب غير مفعل" };

            bool canConnect = await _repo.CanConnectAsync();
            if(!canConnect)
                return new LoginUserResponse { IsSuccess = true, Message = "تعذر الاتصال بالخادم، تأكد من اتصال الشبكة" };

            var session = await _repo.GetLoginSessionAsync(user.UserId);
            await _activityLogService.LogUserLoginAsync(user.UserId);
            return new LoginUserResponse { IsSuccess = true, Message = "تم تسجيل الدخول بنجاح", Session = session };

        }
    }
}
