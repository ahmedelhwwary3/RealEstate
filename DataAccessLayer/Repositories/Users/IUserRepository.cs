using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Users.DTOs;

namespace RepositoryLayer.Repositories.Users
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUserNameAsync(string userName );
        Task<LoginSessionResponse?> GetLoginSessionAsync(long userId);
        Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request);
        Task<bool> IsTheOnlySystemAdminAsync(long userId);
        Task<GetUserById?> GetByIdAsync(long userId);
        Task<bool> IsUniqueUserNameAsync(string userName);
        Task<string?> GetUserNameByIdAsync(long userId);
    }
}
