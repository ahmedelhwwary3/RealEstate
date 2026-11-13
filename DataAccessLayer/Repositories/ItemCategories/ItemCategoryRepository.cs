using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.ItemCategories
{
    public class ItemCategoryRepository : Repository<ItemCategory>, IItemCategoryRepository
    {
        public ItemCategoryRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
