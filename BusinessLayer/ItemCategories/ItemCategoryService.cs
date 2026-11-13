using RepositoryLayer.Repositories.ItemCategories;

namespace BusinessLayer.ItemCategories;

public class ItemCategoryService : IItemCategoryService
{
    private readonly ItemCategoryRepository _repo;

    public ItemCategoryService(ItemCategoryRepository repo)
    {
        _repo = repo;
    }
}
