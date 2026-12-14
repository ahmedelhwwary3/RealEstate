
using DataAccessLayer.Repositories.User.DTOs;
using DataAccessLayer.Repositories.Users.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.Users
{
    public interface IUserRepository : IRepository< Entities.User>
    {
         Entities.User? GetByUserName(string userName );
        LoginSessionResponse? GetLoginSession(long userId);
        List<SearchUsersItemResponse> SearchUsers(SearchUsersRequest request);
        GetUserById? GetById(long userId);
        bool IsUniqueUserName(string userName);
        string? GetUserNameById(long userId);
        enUserType GetUserType(long Id);
    }
}
