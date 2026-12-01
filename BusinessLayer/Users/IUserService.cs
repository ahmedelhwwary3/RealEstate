using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.User.DTOs;

namespace BusinessLayer.Users;

public interface IUserService
{
    Task<List<SearchUsersItemResponse>> SearchUsersAsync(SearchUsersRequest request);
    Task<IsSuccessResponse> DeleteIfNotLoggedAdminAsync(long userId,long adminId);
    Task<IsSuccessResponse> ChangeActivityStatusAsync(long userId); 
    Task<GetUserById?> GetByIdAsync(long userId);
    Task<IsSuccessResponse> UpdateAsync(UpdateUserRequest request);
    Task<IsSuccessAddResponse> AddAsync(AddUserRequest request);
    Task<string?> GetUserNameByIdAsync(long userId);
    Task<IsSuccessResponse> ChangePasswordAsync(ChangeUserPasswordRequest request);
}
