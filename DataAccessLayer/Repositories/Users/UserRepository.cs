//using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.User.DTOs;
using DataAccessLayer.Repositories.Users;
using DataAccessLayer.Repositories.Users.Enums;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.User
{
    public class UserRepository : Repository<Entities.User>, IUserRepository
    {
        public UserRepository(RealEstateDbContext context) : base(context)
        {
        }
        public Entities.User? GetByUserName(string userName)
        {
            return Context.Users.AsNoTracking() 
                .Where(u => u.Username == userName)
                .SingleOrDefault();
        }

        public LoginSessionResponse? GetLoginSession(long userId)
        {
            var query = Context.Users.AsNoTracking().Where(u => u.UserId == userId);

            var userType = query
                .Select(u => u.UserType)
                .SingleOrDefault();

            return userType switch
            {
                enUserType.Admin
                => query
                .Select(u => new LoginSessionResponse
                {
                    AutoLockSetting = Context.Settings.AsNoTracking()
                    .Select(u => u.AdminAutoLockMinutes)
                    .FirstOrDefault(),
                    UserId = u.UserId,
                    UserName = u.Username,
                    UserType = u.UserType
                }).SingleOrDefault(),
                _ => query
                .Select(u => new LoginSessionResponse
                {
                    AutoLockSetting = Context.Settings.AsNoTracking()
                    .Select(u => u.EmployeeAutoLockMinutes)
                    .FirstOrDefault(),
                    UserId = u.UserId,
                    UserName = u.Username,
                    UserType = u.UserType
                }).SingleOrDefault(),
            };
        }
        public GetUserById? GetById(long userId)
        {
            return Context.Users.AsNoTracking()
                .Where(u => u.UserId == userId)
                .Select(u => new GetUserById
                {
                    IsActive = u.IsActive,
                    FullName = u.FullName,
                    UserName = u.Username,
                    UserType = u.UserType
                }).SingleOrDefault();
        }
          
        public List<SearchUsersItemResponse> SearchUsers(SearchUsersRequest request)
        {  
            var query = Context.Users.AsNoTracking().Where(
                u => u.FullName.Contains(request.SearchText)
                || u.Username.Contains(request.SearchText));

            query = query
                .Where(u => request.IsActive == null || u.IsActive == request.IsActive)
                .Where(u => request.UserType == null || u.UserType == request.UserType);

            var result = query
            .Select(u => new SearchUsersItemResponse
            {
                CreatedDate = u.CreatedAt,
                FullName = u.FullName,
                IsActive = u.IsActive,
                UserId = u.UserId,
                Username = u.Username,
                UserType = u.UserType 
            })
            .OrderBy(u=>u.FullName)
            .ThenBy(u=>u.CreatedDate)
            .ToList();
            return result;
        }

        public bool ExistsByUserName(string userName)
        {
            return Context.Users
                .AsNoTracking()
                .Any(u => u.Username == userName);
        }

        public string? GetUserNameById(long userId)
        {
            return Context.Users.AsNoTracking()
                .Where(u => u.UserId == userId)
                .Select(u => u.Username)
                .SingleOrDefault();
        }

        public enUserType GetUserType(long Id)
        {
            return Context.Users
                .Where(u => u.UserId == Id)
                .Select(u=>u.UserType)
                .SingleOrDefault();
        }
    }
}
