using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Setting.DTOs;

namespace BusinessLayer.Settings;

public interface ISettingService
{
    GetSettingsResponse? GetSettings();
    IsSuccessResponse Save(SaveSettingsRequest request);
}
