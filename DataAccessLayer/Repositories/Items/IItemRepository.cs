using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Items.DTOs;

namespace RepositoryLayer.Repositories.Items
{
    public interface IItemRepository : IRepository< Item>
    {
        List<AvailableForPurchaseItemResponse> SearchAvailableForPurchaseItems(SearchAvailableItemsRequest request);
        List<AvailableForIssueItemResponse> SearchAvailableForIssueItems(SearchAvailableItemsRequest request);
        List<ItemResponse> SearchItems(SearchItemsRequest request);
        GetItemResonse? GetItemById(long itemId);
        bool ExistsByName(string name);
        GetItemDetailsResponse? GetItemDetails(long itemId);
    }
}
