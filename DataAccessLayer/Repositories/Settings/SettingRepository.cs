 
using DataAccessLayer.Repositories.Setting.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.Settings
{
    public class SettingRepository : Repository< Entities.Setting>, ISettingRepository
    {
        public SettingRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task< Entities.Setting?> GetFullSettingsAsync()
        {
            return await Context.Settings.SingleOrDefaultAsync();
        }

        public async Task<GetSettingsResponse?> GetSettingsAsync()
        {
            return await Context.Settings
                .AsNoTracking()
                .Select(s=>new GetSettingsResponse
            {
                    AdminAutoLockMinutes=s.AdminAutoLockMinutes,
                    EmployeeAutoLockMinutes=s.EmployeeAutoLockMinutes, 
                    BackupTime=s.BackupTime ,
                    Address=s.Address,
                    CompanyName=s.CompanyName,
                    LogoPath=s.LogoPath,
                    MainPhone=s.MainPhone,
                    SecondaryPhone=s.SecondaryPhone
            }).SingleOrDefaultAsync();
        }

        public async Task<bool> IsInitialSettingsAsync()
        {
            return !await Context.Settings.AnyAsync();
        }
    }
}
