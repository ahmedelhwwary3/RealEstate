using DataAccessLayer.Repositories.Users.DTOs;
using DataAccessLayer.DTOs;

namespace BusinessLayer.Users;

public interface IUserService
{
    Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request);
    Task<IsSuccessResponse> DeleteIfNotLoggedAdminAsync(long userId,long adminId);
    Task<IsSuccessResponse> ChangeActivityStatusAsync(long userId);
    Task<bool> IsTheOnlySystemAdminAsync(long userId);
    Task<GetUserById?> GetByIdAsync(long userId);
    Task<IsSuccessResponse> UpdateAsync(UpdateUserRequest request);
    Task<IsSuccessResponse> AddAsync(AddUserRequest request);
    Task<string?> GetUserNameByIdAsync(long userId);
    Task<IsSuccessResponse> ChangePasswordAsync(ChangeUserPasswordRequest request);
}
