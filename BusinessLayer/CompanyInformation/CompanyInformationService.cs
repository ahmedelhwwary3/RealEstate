using RepositoryLayer.Repositories.CompanyInformation;

namespace BusinessLayer.CompanyInformation;

public class CompanyInformationService : ICompanyInformationService
{
    private readonly ICompanyInformationRepository _repo;

    public CompanyInformationService(ICompanyInformationRepository repo)
    {
        _repo = repo;
    }
}
