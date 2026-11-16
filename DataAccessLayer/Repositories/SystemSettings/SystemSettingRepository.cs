using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SystemSettings.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.SystemSettings
{
    public class SystemSettingRepository : Repository<SystemSetting>, ISystemSettingRepository
    {
        public SystemSettingRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<SystemSetting?> GetFullSettingsAsync()
        {
            return await Context.SystemSettings.SingleOrDefaultAsync();
        }

        public async Task<GetSystemSettingsResponse?> GetSettingsAsync()
        {
            return await Context.SystemSettings
                .Select(s=>new GetSystemSettingsResponse
            {
                    AdminAutoLockMinutes=s.AdminAutoLockMinutes,
                    EmployeeAutoLockMinutes=s.EmployeeAutoLockMinutes, 
                    BackupTime=s.BackupTime 
            }).SingleOrDefaultAsync();
        }

        public async Task<bool> IsInitialSettingsAsync()
        {
            return await Context.SystemSettings.AnyAsync();
        }
    }
}
