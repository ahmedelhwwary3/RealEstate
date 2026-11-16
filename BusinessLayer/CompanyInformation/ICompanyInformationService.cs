using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.CompanyInformation.DTOs;

namespace BusinessLayer.CompanyInformation;

public interface ICompanyInformationService
{
    Task<GetCompanyInformationResponse?> GetInformationAsync();
    Task<IsSuccessResponse> SaveCompanyInformationAsync(SaveCompanyInformationRequest request);
}
