using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SystemSettings.DTOs;

namespace BusinessLayer.SystemSettings;

public interface ISystemSettingService
{
    Task<GetSystemSettingsResponse?> GetSettingsAsync();
    Task<IsSuccessResponse> SaveAsync(SaveSystemSettingsRequest request);
}
