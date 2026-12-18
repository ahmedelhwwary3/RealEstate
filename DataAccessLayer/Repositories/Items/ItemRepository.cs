using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Items.DTOs;

namespace RepositoryLayer.Repositories.Items
{
    public class ItemRepository : Repository<DataAccessLayer.Entities.Item>, IItemRepository
    {
        public ItemRepository(RealEstateDbContext context) : base(context)
        {
        }

        public List<AvailableItemResponse> GetAvailableItems()
        {
            return Context.Items
                .Where(i => i.IsActive)
                .Select(i => new AvailableItemResponse
                {
                    Category = i.Category,
                    Unit = i.Unit,
                    ItemId = i.ItemId,
                    ItemName = i.ItemName
                }).ToList();
        }
    }
}
