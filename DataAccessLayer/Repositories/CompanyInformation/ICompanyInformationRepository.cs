using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.CompanyInformation.DTOs;

namespace RepositoryLayer.Repositories.CompanyInformation
{
    public interface ICompanyInformationRepository : IRepository<DataAccessLayer.Entities.CompanyInformation>
    {
        Task<GetCompanyInformationResponse?> GetCompanyInformationAsync();
        Task<DataAccessLayer.Entities.CompanyInformation?> GetCompanyFullInformationAsync();
        Task<bool> IsInitialiInformationAsync();
    }
}
