 
using DataAccessLayer.Repositories.User.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.Users
{
    public interface IUserRepository : IRepository<DataAccessLayer.Entities.User>
    {
        Task<DataAccessLayer.Entities.User?> GetByUserNameAsync(string userName );
        Entities.User? GetByUserName(string userName);
        Task<LoginSessionResponse?> GetLoginSessionAsync(long userId);
        LoginSessionResponse? GetLoginSession(long userId);
        Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request);
        Task<bool> IsTheOnlySystemAdminAsync(long userId);
        Task<GetUserById?> GetByIdAsync(long userId);
        Task<bool> IsUniqueUserNameAsync(string userName);
        Task<string?> GetUserNameByIdAsync(long userId);
    }
}
