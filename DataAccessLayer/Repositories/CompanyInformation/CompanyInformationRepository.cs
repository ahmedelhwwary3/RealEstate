using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.CompanyInformation
{
    public class CompanyInformationRepository : Repository<DataAccessLayer.Entities.CompanyInformation>, ICompanyInformationRepository
    {
        public CompanyInformationRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
