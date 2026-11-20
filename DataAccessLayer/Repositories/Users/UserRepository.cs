
using DataAccessLayer.Enums;
using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.User.DTOs;
using DataAccessLayer.Repositories.Users;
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
            return Context.Users
                .Where(u => u.Username == userName)
                .SingleOrDefault();
        }

        public LoginSessionResponse? GetLoginSession(long userId)
        {
            var query = Context.Users.Where(u => u.UserId == userId);

            var userType = query
                .Select(u => u.UserType)
                .SingleOrDefault();

            return userType switch
            {
                enUserType.Administrator
                => query
                .Select(u => new LoginSessionResponse
                {
                    AutoLockSetting = Context.Settings
                    .Select(u => u.AdminAutoLockMinutes)
                    .FirstOrDefault(),
                    UserId = u.UserId,
                    UserName = u.Username,
                    UserType = u.UserType
                }).SingleOrDefault(),
                _ => query
                .Select(u => new LoginSessionResponse
                {
                    AutoLockSetting = Context.Settings
                    .Select(u => u.EmployeeAutoLockMinutes)
                    .FirstOrDefault(),
                    UserId = u.UserId,
                    UserName = u.Username,
                    UserType = u.UserType
                }).SingleOrDefault(),
            };
        }
        public async Task<Entities.User?> GetByUserNameAsync(string userName)
        {
            return await Context.Users
                .Where(u => u.Username == userName)
                .SingleOrDefaultAsync();
        }

        public async Task<LoginSessionResponse?> GetLoginSessionAsync(long userId)
        {
            var query = Context.Users.Where(u => u.UserId == userId);

            var userType = await query
                .Select(u => u.UserType)
                .SingleOrDefaultAsync();

            return userType switch
            {
                enUserType.Administrator
                => await query
                .Select(u => new LoginSessionResponse
                {
                    AutoLockSetting = Context.Settings
                    .Select(u => u.AdminAutoLockMinutes)
                    .FirstOrDefault(),
                    UserId = u.UserId,
                    UserName = u.Username,
                    UserType = u.UserType
                }).SingleOrDefaultAsync(),
                _ => await query
                .Select(u => new LoginSessionResponse
                {
                    AutoLockSetting = Context.Settings
                    .Select(u => u.EmployeeAutoLockMinutes)
                    .FirstOrDefault(),
                    UserId = u.UserId,
                    UserName = u.Username,
                    UserType = u.UserType
                }).SingleOrDefaultAsync(),
            }; 
        }

        public async Task<GetUserById?> GetByIdAsync(long userId)
        {
            return await Context.Users
                .Where(u => u.UserId == userId)
                .Select(u => new GetUserById
                {
                    IsActive = u.IsActive,
                    FullName = u.FullName,
                    UserName = u.Username,
                    UserType = u.UserType
                }).SingleOrDefaultAsync();
        }

        public async Task<bool> IsTheOnlySystemAdminAsync(long userId)
        {
            return await Context.Users
                .Where(u => u.UserId != userId &&
                    Context.Users
                     .Where(u => u.UserId == userId)
                     .Any(u => u.UserType == enUserType.Administrator))
                .AllAsync(u => u.UserType != enUserType.Administrator);
        }

        public async Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request)
        {
            enUserType? type = request.UserType switch
            {
                enUserTypeFilter.Administrator => enUserType.Administrator,
                enUserTypeFilter.Employee => enUserType.Employee,
                _ => null
            };

            bool? isActive = request.Status switch
            {
                enRecordStatusFilter.Active => true,
                enRecordStatusFilter.Inactive => false, 
                _ => null
            };

            var query = Context.Users.Where(
                u => u.FullName.Contains(request.SearchText)
                || u.Username.Contains(request.SearchText));

            query = query
                .Where(u => isActive == null || u.IsActive == isActive)
                .Where(u => type == null || u.UserType == type);

            var result = await query
            .Select(u => new SearchUsersResponse
            {
                CreatedDate = u.CreatedAt,
                FullName = u.FullName,
                IsActive = u.IsActive,
                UserId = u.UserId,
                Username = u.Username,
                UserType = u.UserType 
            })
            .ToListAsync();
            return result;
        }

        public async Task<bool> IsUniqueUserNameAsync(string userName)
        {
            return await Context.Users.AllAsync(u => u.Username != userName);
        }

        public async Task<string?> GetUserNameByIdAsync(long userId)
        {
            return await Context.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.Username)
                .SingleOrDefaultAsync();
        }

     
    }
}
