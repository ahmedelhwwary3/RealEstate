using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Setting.DTOs;

namespace BusinessLayer.SystemSettings;

public interface ISystemSettingService
{
    Task<GetSystemSettingsResponse?> GetSettingsAsync();
    Task<IsSuccessResponse> SaveAsync(SaveSystemSettingsRequest request);
}
