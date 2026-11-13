using RepositoryLayer.Repositories.ItemCategories;

namespace BusinessLayer.ItemCategories;

public class temCategoryService : ItemCategoryService
{
    private readonly ItemCategoryRepository _repo;

    public temCategoryService(ItemCategoryRepository repo)
    {
        _repo = repo;
    }
}
