using DataAccessLayer;
using DataAccessLayer.Entities;

namespace DataAccessLayer.Repositories.MaterialIssues
{
    public class MaterialIssueRepository : Repository<Entities.MaterialIssue>, IMaterialIssueRepository
    {
        public MaterialIssueRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
