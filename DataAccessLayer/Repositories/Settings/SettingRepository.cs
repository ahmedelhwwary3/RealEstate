 
using DataAccessLayer.Repositories.Setting.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories.Settings
{
    public class SettingRepository : Repository< Entities.Setting>, ISettingRepository
    {
        public SettingRepository(RealEstateDbContext context) : base(context)
        {
        }

        public  Entities.Setting? GetFullSettings()
        {
            return Context.Settings.SingleOrDefault();
        }

        public GetSettingsResponse? GetSettings()
        {
            return Context.Settings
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
            }).SingleOrDefault();
        }

        public bool IsInitialSettings()
        {
            return !Context.Settings.Any();
        }
    }
}
