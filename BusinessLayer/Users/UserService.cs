
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Repositories.User;
using DataAccessLayer.Repositories.User.DTOs;
using DataAccessLayer.Repositories.Users;
using DataAccessLayer.Repositories.Users.Enums;
using System.Text.RegularExpressions;

namespace BusinessLayer.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;
    public UserService(
        IUserRepository repo)
    {
        _repo = repo;
    }

    public IsSuccessAddResponse Add(AddUserRequest request)
    {
        if (request.Password != request.ConfirmPassword)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "كلمتا السر غير متطابقتان."
            };

        var uniqueResult = IsUserNameUnique(request.UserName);
        if (!uniqueResult.IsSuccess)
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "اسم المستخدم موجود بالفعل"
            }; 

        if (string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(request.ConfirmPassword))
        {
            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "كلمة السر غير صحيحة.يجب أن تكون 6 أحرف على الأقل."
            };
        }

        bool isValidPassword = Regex.IsMatch(request.Password, GlobalFormats.Password);
        if (!isValidPassword)

            return new IsSuccessAddResponse
            {
                IsSuccess = false,
                Message = "كلمة السر غير صحيحة.يجب أن تكون 6 أحرف على الأقل."
            };

        var user = new User
        {
            CreatedAt = DateTime.UtcNow,
            FullName = request.FullName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password), 
            Username = request.UserName,
            IsActive=true,
            UserType=request.UserType  
        }; 

        _repo.Add(user);
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessAddResponse
        {
            IsSuccess = true,
            Message = "تم إضافة المستخدم بنجاح.",
            Id=user.UserId
        };

    }

    public IsSuccessResponse ChangeActivityStatus(long userId)
    {
        var user = _repo.Find(userId);
        if (user == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المستخدم غير موجود أو ربما تم حذفه بالفعل."
            };
          
        bool isActive = user.IsActive; 
        string newStatus = isActive ? "تعطيل" : "تنشيط";
        user.IsActive = !isActive;
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessResponse { IsSuccess = true, Message = $"تم {newStatus} المستخدم بنجاح." };
    }

    public IsSuccessResponse ChangePassword(ChangeUserPasswordRequest request)
    {
        var userToUpdate = _repo.Find(request.UserId);
        var loggedUser = _repo.Find(request.LoggedUserId);

        if (loggedUser.UserType != enUserType.Admin)
        {
            if (string.IsNullOrEmpty(request.CurrentPassword))
            {
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "المستخدم غير المدير يجب أن يدخل كلمة السر الحالية."
                };
            }

            bool isCorrectPassword = BCrypt.Net.BCrypt.Verify(request.CurrentPassword, userToUpdate.PasswordHash);
            if (!isCorrectPassword)
                return new IsSuccessResponse
                {
                    IsSuccess = false,
                    Message = "كلمة السر غير صحيحة."
                };
        }

        if (string.Equals(request.NewPassword, request.CurrentPassword))
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "كلمة السر تطابق القديمة."
            };
        }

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
         

        if (string.IsNullOrEmpty(request.NewPassword) || string.IsNullOrEmpty(request.ConfirmPassword))
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "كلمة السر غير صحيحة.يجب أن تكون 6 أحرف على الأقل."
            };
        }

        bool isValidPassword = Regex.IsMatch(request.NewPassword, GlobalFormats.Password);
        if (!isValidPassword)

            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "كلمة السر غير صحيحة.يجب أن تكون 6 أحرف على الأقل."
            };

        userToUpdate.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تغيير كلمة السر بنجاح."
        };
    }

    public IsSuccessResponse DeleteIfNotLoggedAdmin(long userToDeleteId, long loggedAdminId)
    {
        var user = _repo.Find(userToDeleteId);

        if (userToDeleteId == loggedAdminId)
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
         
        _repo.Delete(user); 
        try
        {
            int rowsAffected = _repo.SaveChanges();
        }
        catch 
        {
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "فشل الحذف.المستخدم مرتبط بسجلات بالفعل."
            };
        }
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم حذف المستخدم بنجاح."
        };
    }

    public GetUserById? GetById(long userId)
    {
        return _repo.GetById(userId);
    }

    public string? GetUserNameById(long userId)
    {
        return _repo.GetUserNameById(userId);
    }

    public IsSuccessResponse IsUserNameUnique(string userName, long? userId=null)
    {
        if (userId.HasValue)
        {
            var user = _repo.Find(userId.Value);
            if (user == null)
                return new IsSuccessResponse
                {
                    IsSuccess=false,
                    Message="المستخدم غير موجود."
                };
            if (user.Username == userName)
                return new IsSuccessResponse
                {
                    IsSuccess = true
                };
        }

        bool exists = _repo.ExistsByUserName(userName);
        return exists ?
            new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "اسم المستخدم موجود بالفعل."
            } : new IsSuccessResponse
            {
                IsSuccess = true
            };
    }

    public List<SearchUsersItemResponse> SearchUsers(SearchUsersRequest request)
    {
        return _repo.SearchUsers(request);
    }

    public IsSuccessResponse Update(UpdateUserRequest request)
    {
        var user = _repo.Find(request.UserId);
        if (user == null)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "المستخدم غير موجود."
            }; 
          
        user.IsActive = request.IsActive;
        user.FullName = request.FullName;
        user.UserType = request.UserType;
        var uniqueResult = IsUserNameUnique(request.UserName,request.UserId);
        if (!uniqueResult.IsSuccess)
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "اسم المستخدم موجود بالفعل"
            };

        user.Username = request.UserName;
        int rowsAffected = _repo.SaveChanges();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تعديل المستخدم بنجاح."
        };
    }
}
