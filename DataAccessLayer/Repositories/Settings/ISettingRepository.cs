 
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Setting.DTOs;

namespace DataAccessLayer.Repositories.Settings
{
    public interface ISettingRepository : IRepository<DataAccessLayer.Entities.Setting>
    {
        GetSettingsResponse? GetSettings();
        bool IsInitialSettings();
        DataAccessLayer.Entities.Setting? GetFullSettings();

    }
}
