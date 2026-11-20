 
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Setting.DTOs;

namespace DataAccessLayer.Repositories.Settings
{
    public interface ISettingRepository : IRepository<DataAccessLayer.Entities.Setting>
    {
        Task<GetSettingsResponse?> GetSettingsAsync();
        Task<bool> IsInitialSettingsAsync();
        Task<DataAccessLayer.Entities.Setting?> GetFullSettingsAsync();

    }
}
