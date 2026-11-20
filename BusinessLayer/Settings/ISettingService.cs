using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Setting.DTOs;

namespace BusinessLayer.Settings;

public interface ISettingService
{
    Task<GetSettingsResponse?> GetSettingsAsync();
    Task<IsSuccessResponse> SaveAsync(SaveSettingsRequest request);
}
