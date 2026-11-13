using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.MaterialIssues
{
    public class MaterialIssueRepository : Repository<MaterialIssue>, IMaterialIssueRepository
    {
        public MaterialIssueRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
