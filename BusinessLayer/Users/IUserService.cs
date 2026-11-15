using DataAccessLayer.Repositories.Users.DTOs;
using DataAccessLayer.DTOs;

namespace BusinessLayer.Users;

public interface IUserService
{
    Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request);
    Task<IsSuccessResponse> DeleteIfNotLoggedAdminAsync(long userId,long adminId);
}
