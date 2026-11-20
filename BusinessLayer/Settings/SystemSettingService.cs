using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Setting;
using DataAccessLayer.Repositories.Setting.DTOs;
using DataAccessLayer.Repositories.Settings;
using System.Net;

namespace BusinessLayer.Settings;

public class SystemSettingService : ISystemSettingService
{
    private readonly ISettingRepository _repo;

    public SystemSettingService(ISettingRepository repo)
    {
        _repo = repo;
    }

    public async Task<GetSettingsResponse?> GetSettingsAsync()
    {
        return await _repo.GetSettingsAsync();
    }

    public async Task<IsSuccessResponse> SaveAsync(SaveSettingsRequest request)
    { 
        if (request.BackupTime.Hour > 23 || request.BackupTime.Hour < 0)
            return new IsSuccessResponse
            {
                IsSuccess=false,
                Message= "وقت النسخ غير صحيح."
            };
        if (string.IsNullOrEmpty(request.CompanyName))
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "يجب إدخال اسم الشركة / المقاول."
            };
        bool isInitialSettings = await _repo.IsInitialSettingsAsync();
        if (isInitialSettings)
        {
            var settings = new Setting
            {
                AdminAutoLockMinutes=request.AdminAutoLockMinutes,
                EmployeeAutoLockMinutes=request.EmployeeAutoLockMinutes,
                ModifiedAt=DateTime.UtcNow,
                BackupTime=request.BackupTime ,
                Address=request.Address,
                CompanyName=request.CompanyName,
                LogoPath=request.LogoPath,
                MainPhone=request.MainPhone,
                ModifiedBy=request.ModifiedBy,
                SecondaryPhone=request.SecondaryPhone 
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
        prevSettings.EmployeeAutoLockMinutes = request.EmployeeAutoLockMinutes;
        prevSettings.ModifiedAt = DateTime.UtcNow;
        prevSettings.BackupTime = request.BackupTime;
        prevSettings.Address = request.Address;
        prevSettings.CompanyName = request.CompanyName;
        prevSettings.LogoPath = request.LogoPath;
        prevSettings.MainPhone = request.MainPhone;
        prevSettings.ModifiedBy = request.ModifiedBy;
        prevSettings.SecondaryPhone = request.SecondaryPhone;
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تحديث إعدادات النظام بنجاح."
        };
    }
}
