using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Items.DTOs;

namespace RepositoryLayer.Repositories.Items
{
    public interface IItemRepository : IRepository< Item>
    {
        List<AvailableItemResponse> GetAvailableItems(SearchAvailableItemsRequest request); 
        List<ItemResponse> SearchItems(SearchItemsRequest request);
        GetItemResonse? GetItemById(long itemId);
        bool ExistsByName(string name);
    }
}
