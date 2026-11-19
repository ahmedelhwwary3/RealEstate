 
using DataAccessLayer.Repositories.Setting.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.Settings
{
    public class SettingRepository : Repository<DataAccessLayer.Entities.Setting>, ISettingRepository
    {
        public SettingRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<DataAccessLayer.Entities.Setting?> GetFullSettingsAsync()
        {
            return await Context.Settings.SingleOrDefaultAsync();
        }

        public async Task<GetSystemSettingsResponse?> GetSettingsAsync()
        {
            return await Context.Settings
                .Select(s=>new GetSystemSettingsResponse
            {
                    AdminAutoLockMinutes=s.AdminAutoLockMinutes,
                    EmployeeAutoLockMinutes=s.EmployeeAutoLockMinutes, 
                    BackupTime=s.BackupTime 
            }).SingleOrDefaultAsync();
        }

        public async Task<bool> IsInitialSettingsAsync()
        {
            return await Context.Settings.AnyAsync();
        }
    }
}
