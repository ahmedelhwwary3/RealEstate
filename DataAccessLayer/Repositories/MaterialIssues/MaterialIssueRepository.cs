using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.MaterialIssues
{
    public class MaterialIssueRepository : Repository<DataAccessLayer.Entities.MaterialIssue>, IMaterialIssueRepository
    {
        public MaterialIssueRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
