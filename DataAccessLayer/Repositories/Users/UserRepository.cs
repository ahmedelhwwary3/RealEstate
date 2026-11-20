 
using DataAccessLayer.Enums;
using DataAccessLayer.Enums.Filters;
using DataAccessLayer.Repositories.User.DTOs;
using DataAccessLayer.Repositories.Users; 
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Enums;

namespace DataAccessLayer.Repositories.User
{
    public class UserRepository : Repository<DataAccessLayer.Entities.User>, IUserRepository
    {
        public UserRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<DataAccessLayer.Entities.User?> GetByUserNameAsync(string userName)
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

            //return userType switch
            //{
            //    enUserType.Administrator
            //    => await query
            //    .Select(u => new LoginSessionResponse
            //    {
            //        AutoLockSetting = Context.SystemSettings
            //        .Select(u => u.AdminAutoLockMinutes)
            //        .FirstOrDefault(),
            //        UserId = u.UserId,
            //        UserName = u.Username,
            //        UserType = u.UserType
            //    }).SingleOrDefaultAsync(),
            //    _ => await query
            //    .Select(u => new LoginSessionResponse
            //    {
            //        AutoLockSetting = Context.SystemSettings
            //        .Select(u => u.EmployeeAutoLockMinutes)
            //        .FirstOrDefault(),
            //        UserId = u.UserId,
            //        UserName = u.Username,
            //        UserType = u.UserType
            //    }).SingleOrDefaultAsync(),
            //};
            return null;
        }

        public async Task<GetUserById?> GetByIdAsync(long userId)
        {
            //return await Context.Users
            //    .Where(u => u.UserId == userId)
            //    .Select(u => new GetUserById
            //    {
            //        IsActive = u.Status == enRecordStatus.Active,
            //        FullName = u.FullName,
            //        UserName = u.Username,
            //        UserType = u.UserType
            //    }).SingleOrDefaultAsync();
            return null;
        }

        public async Task<bool> IsTheOnlySystemAdminAsync(long userId)
        { 
            return  new bool();
            //return await Context.Users
            //    .Where(u => u.UserId != userId &&
            //        Context.Users
            //         .Where(u => u.UserId == userId)
            //         .Any(u => u.UserType == enUserType.Administrator))
            //    .AllAsync(u => u.UserType != enUserType.Administrator);
        }

        public async Task<List<SearchUsersResponse>> SearchUsersAsync(SearchUsersRequest request)
        {
            enUserType? type = request.UserType switch
            {
                enUserTypeFilter.Administrator => enUserType.Administrator,
                enUserTypeFilter.Employee => enUserType.Employee,
                _ => null
            };

            enRecordStatus? status = request.Status switch
            {
                enRecordStatusFilter.Active => enRecordStatus.Active,
                enRecordStatusFilter.Inactive => enRecordStatus.Inactive,
                enRecordStatusFilter.Deleted => enRecordStatus.Deleted,
                _ => null
            };

            var query = Context.Users.Where(
                u => u.FullName.Contains(request.SearchText)
                || u.Username.Contains(request.SearchText));

            //query = query
            //    .Where(u => status == null || u.Status == status)
            //    .Where(u => type == null || u.Status == status);

            //var result =  await query
            //.Select(u => new SearchUsersResponse
            //{
            //    CreatedDate = u.CreatedAt,
            //    FullName = u.FullName,
            //    Status = u.Status,
            //    UserId = u.UserId,
            //    Username = u.Username,
            //    UserType = u.UserType,
            //    LastLogin =
            //    u.ActivityLogs
            //     .Where(l => l.ActionType == enActivityLogActionType.Login)
            //     .OrderByDescending(l => l.ActivityLogId)
            //     .Select(l => l.CreatedAt)
            //     .First()
            //})
            //.ToListAsync();

            return null;// result;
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
