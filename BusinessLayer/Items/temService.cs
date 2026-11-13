using RepositoryLayer.Repositories.Items;

namespace BusinessLayer.Items;

public class temService : ItemService
{
    private readonly ItemRepository _repo;

    public temService(ItemRepository repo)
    {
        _repo = repo;
    }
}
