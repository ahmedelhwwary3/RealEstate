using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.MaterialIssueItems
{
    public class MaterialIssueItemRepository : Repository<DataAccessLayer.Entities.MaterialIssueItem>, IMaterialIssueItemRepository
    {
        public MaterialIssueItemRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
