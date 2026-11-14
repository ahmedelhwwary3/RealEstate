using DataAccessLayer.Repositories.Users.DTOs;

namespace BusinessLayer.Users;

public interface IUserService
{
    Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request);
}
