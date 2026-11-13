using RepositoryLayer.Repositories.PurchaseReturnItems;

namespace BusinessLayer.PurchaseReturnItems;

public class PurchaseReturnItemService : IPurchaseReturnItemService
{
    private readonly IPurchaseReturnItemRepository _repo;

    public PurchaseReturnItemService(IPurchaseReturnItemRepository repo)
    {
        _repo = repo;
    }
}
