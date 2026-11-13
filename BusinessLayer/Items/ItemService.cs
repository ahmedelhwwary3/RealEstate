using RepositoryLayer.Repositories.Items;

namespace BusinessLayer.Items;

public class ItemService : IItemService
{
    private readonly ItemRepository _repo;

    public ItemService(ItemRepository repo)
    {
        _repo = repo;
    }
}
