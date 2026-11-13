using RepositoryLayer.Repositories.OtherIncomeCategories;

namespace BusinessLayer.OtherIncomeCategories;

public class OtherIncomeCategoryService : IOtherIncomeCategoryService
{
    private readonly IOtherIncomeCategoryRepository _repo;

    public OtherIncomeCategoryService(IOtherIncomeCategoryRepository repo)
    {
        _repo = repo;
    }
}
