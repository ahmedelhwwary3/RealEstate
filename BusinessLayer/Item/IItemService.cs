using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.Items.DTOs;

namespace BusinessLayer.Item;

public interface IItemService
{
    List<AvailableItemResponse> SearchAvailableItems(SearchAvailableItemsRequest request);
    List<ItemResponse> SearchItems(SearchItemsRequest request);
    IsSuccessResponse Delete(long itemId,long userId);
    IsSuccessResponse ChangeActivityStatus(long itemId);
    GetItemResonse? GetItemById(long itemId);
    IsSuccessResponse IsUniqueName(string name,long? itemId=null);
    IsSuccessAddResponse Add(AddItemRequest request);
    IsSuccessResponse Update(UpdateItemRequest request);
}
