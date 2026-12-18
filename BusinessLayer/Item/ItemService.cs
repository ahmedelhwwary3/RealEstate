
using DataAccessLayer.Repositories.Items.DTOs;
using RepositoryLayer.Repositories.Items;

namespace BusinessLayer.Item;

public class ItemService : IItemService
{
    private readonly IItemRepository _repo;

    public ItemService(IItemRepository repo)
    {
        _repo = repo;
    }

    public List<AvailableItemResponse> GetAvailableItems()
    {
        return _repo.GetAvailableItems();
    }
}
