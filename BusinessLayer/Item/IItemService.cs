using DataAccessLayer.Repositories.Items.DTOs;

namespace BusinessLayer.Item;

public interface IItemService
{
    List<AvailableItemResponse> SearchAvailableItems(SearchAvailableItemsRequest request);
}
