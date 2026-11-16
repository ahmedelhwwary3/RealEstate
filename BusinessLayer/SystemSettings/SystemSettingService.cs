using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SystemSettings.DTOs;
using RepositoryLayer.Repositories.SystemSettings;

namespace BusinessLayer.SystemSettings;

public class SystemSettingService : ISystemSettingService
{
    private readonly ISystemSettingRepository _repo;

    public SystemSettingService(ISystemSettingRepository repo)
    {
        _repo = repo;
    }

    public Task<GetSystemSettingsResponse?> GetSettingsAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<IsSuccessResponse> SaveAsync(SaveSystemSettingsRequest request)
    { 
        if (request.BackupTime.Hour > 23 || request.BackupTime.Hour < 0)
            return new IsSuccessResponse
            {
                IsSuccess=false,
                Message= "وقت النسخ غير صحيح."
            };

        bool isInitialSettings = await _repo.IsInitialSettingsAsync();
        if (isInitialSettings)
        {
            var settings = new SystemSetting
            {
                AdminAutoLockMinutes=request.AdminAutoLockMinutes,
                EmployeeAutoLockMinutes=request.EmployeeAutoLockMinutes,
                ModifiedAt=DateTime.UtcNow,
                BackupTime=request.BackupTime 
            };

            await _repo.AddAsync(settings);
            int rowsAffected0 = await _repo.SaveChangesAsync();
            return new IsSuccessResponse
            { 
                IsSuccess=true,
                Message="تم إنشاء إعدادات النظام بنجاح."
            };
        }

        var prevSettings = await _repo.GetFullSettingsAsync();
        prevSettings.AdminAutoLockMinutes = request.AdminAutoLockMinutes;
        prevSettings.BackupTime = request.BackupTime;
        prevSettings.EmployeeAutoLockMinutes = request.EmployeeAutoLockMinutes;
        prevSettings.ModifiedAt = DateTime.UtcNow;
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تحديث إعدادات النظام بنجاح."
        };
    }
}
