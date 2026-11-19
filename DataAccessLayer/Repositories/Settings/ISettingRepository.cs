 
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Setting.DTOs;

namespace DataAccessLayer.Repositories.Settings
{
    public interface ISettingRepository : IRepository<DataAccessLayer.Entities.Setting>
    {
        Task<GetSystemSettingsResponse?> GetSettingsAsync();
        Task<bool> IsInitialSettingsAsync();
        Task<DataAccessLayer.Entities.Setting?> GetFullSettingsAsync();

    }
}
