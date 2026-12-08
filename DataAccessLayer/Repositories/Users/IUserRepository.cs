 
using DataAccessLayer.Repositories.User.DTOs;
using DataAccessLayer.Repositories.Users.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.Users
{
    public interface IUserRepository : IRepository< Entities.User>
    {
        Task< Entities.User?> GetByUserNameAsync(string userName );
        Entities.User? GetByUserName(string userName);
        Task<LoginSessionResponse?> GetLoginSessionAsync(long userId);
        LoginSessionResponse? GetLoginSession(long userId);
        Task<List<SearchUsersItemResponse>> SearchUsersAsync(SearchUsersRequest request); 
        Task<GetUserById?> GetByIdAsync(long userId);
        Task<bool> IsUniqueUserNameAsync(string userName);
        Task<string?> GetUserNameByIdAsync(long userId);
        Task<enUserType> GetUserTypeAsync(long Id);
    }
}
