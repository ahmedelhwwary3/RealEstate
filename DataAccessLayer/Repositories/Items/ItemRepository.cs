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

        public List<AvailableItemResponse> GetAvailableItems(SearchAvailableItemsRequest request)
        {
            return Context.Items
                .Where(i => i.IsActive &&
                (request.Category==null||i.Category==request.Category)&&
                (string.IsNullOrEmpty(request.ItemName)||i.ItemName.Contains(request.ItemName)))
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
