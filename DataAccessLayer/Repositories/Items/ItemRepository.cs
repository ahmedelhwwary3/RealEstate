using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.Items
{
    public class ItemRepository : Repository<DataAccessLayer.Entities.Item>, IItemRepository
    {
        public ItemRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
