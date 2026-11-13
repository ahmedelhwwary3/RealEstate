using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.MaterialIssueItems
{
    public class MaterialIssueItemRepository : Repository<MaterialIssueItem>, IMaterialIssueItemRepository
    {
        public MaterialIssueItemRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
