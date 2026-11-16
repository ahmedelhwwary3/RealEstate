using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.CompanyInformation.DTOs;
using RepositoryLayer.Repositories.CompanyInformation;

namespace BusinessLayer.CompanyInformation;

public class CompanyInformationService : ICompanyInformationService
{
    private readonly ICompanyInformationRepository _repo;

    public CompanyInformationService(ICompanyInformationRepository repo)
    {
        _repo = repo;
    }

    public async Task<GetCompanyInformationResponse?> GetInformationAsync()
    {
        return await _repo.GetCompanyInformationAsync();
    }

    public async Task<IsSuccessResponse> SaveCompanyInformationAsync(SaveCompanyInformationRequest request)
    { 
        if(string.IsNullOrEmpty(request.CompanyName))
            return new IsSuccessResponse
            {
                IsSuccess = false,
                Message = "يجب إدخال اسم الشركة / المقاول."
            };

        bool isInitialiInfo = await _repo.IsInitialiInformationAsync();
        if (isInitialiInfo)
        {
            var initInfo = new DataAccessLayer.Entities.CompanyInformation
            {
                Address = request.Address,
                ModifiedAt = DateTime.UtcNow,
                CompanyName = request.CompanyName,
                LogoPath = request.LogoPath,
                MainPhone = request.MainPhone,
                SecondaryPhone = request.SecondaryPhone
            };
            await _repo.AddAsync(initInfo);
            int rowsAffected0 = await _repo.SaveChangesAsync();
            return new IsSuccessResponse
            {
                IsSuccess = true,
                Message = "تم تسجيل معلومات الشركة بنجاح."
            };
        }

        var prevInfo = await _repo.GetCompanyFullInformationAsync();
        prevInfo.Address = request.Address;
        prevInfo.CompanyName = request.CompanyName;
        prevInfo.LogoPath = request.LogoPath;
        prevInfo.MainPhone = request.MainPhone;
        prevInfo.SecondaryPhone = request.SecondaryPhone;
        prevInfo.ModifiedAt = DateTime.UtcNow;
        int rowsAffected = await _repo.SaveChangesAsync();
        return new IsSuccessResponse
        {
            IsSuccess = true,
            Message = "تم تحديث معلومات الشركة بنجاح."
        };
    }
}
