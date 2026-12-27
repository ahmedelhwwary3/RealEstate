using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.User.DTOs;

namespace BusinessLayer.Users;

public interface IUserService
{
    List<SearchUsersItemResponse> SearchUsers(SearchUsersRequest request);
    IsSuccessResponse DeleteIfNotLoggedAdmin(long userId,long adminId);
    IsSuccessResponse ChangeActivityStatus(long userId);
    GetUserById? GetById(long userId);
    IsSuccessResponse Update(UpdateUserRequest request);
    IsSuccessAddResponse Add(AddUserRequest request);
    string? GetUserNameById(long userId);
    IsSuccessResponse ChangePassword(ChangeUserPasswordRequest request);
    IsSuccessResponse IsUserNameUnique(string userName,long? userId=null);
}
