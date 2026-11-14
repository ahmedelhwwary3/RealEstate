using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.Users.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.Users
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUserNameAsync(string userName )
        {
            return await Context.Users
                .Where(u=>u.Username==userName)
                .SingleOrDefaultAsync();
        }

        public async Task<LoginSessionResponse?> GetLoginSessionAsync(long userId)
        {
            var query = Context.Users.Where(u => u.UserId == userId);

            var userType =await query
                .Select(u => u.UserType)
                .SingleOrDefaultAsync();

            return userType switch
            {
                enUserType.Administrator 
                =>await query
                .Select(u=> new LoginSessionResponse 
                { 
                    AutoLockSetting=Context.SystemSettings
                    .Select(u=>u.AdminAutoLockMinutes)
                    .FirstOrDefault(),
                    UserId=u.UserId,
                    UserName=u.Username,
                    UserType=u.UserType
                }).SingleOrDefaultAsync(),
                _ =>await query
                .Select(u => new LoginSessionResponse
                {
                    AutoLockSetting = Context.SystemSettings
                    .Select(u => u.EmployeeAutoLockMinutes)
                    .FirstOrDefault(),
                    UserId = u.UserId,
                    UserName = u.Username,
                    UserType = u.UserType
                }).SingleOrDefaultAsync(),
            };
        }
    }
}
