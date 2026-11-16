using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SystemSettings.DTOs;

namespace RepositoryLayer.Repositories.SystemSettings
{
    public interface ISystemSettingRepository : IRepository<SystemSetting>
    {
        Task<GetSystemSettingsResponse?> GetSettingsAsync();
        Task<bool> IsInitialSettingsAsync();
        Task<SystemSetting?> GetFullSettingsAsync();

    }
}
