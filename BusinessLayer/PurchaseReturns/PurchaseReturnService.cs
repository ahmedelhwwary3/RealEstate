using RepositoryLayer.Repositories.PurchaseReturns;

namespace BusinessLayer.PurchaseReturns;

public class PurchaseReturnService : IPurchaseReturnService
{
    private readonly IPurchaseReturnRepository _repo;

    public PurchaseReturnService(IPurchaseReturnRepository repo)
    {
        _repo = repo;
    }
}
