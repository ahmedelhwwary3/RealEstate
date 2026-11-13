using RepositoryLayer.Repositories.ItemStockBalances;

namespace BusinessLayer.ItemStockBalances;

public class temStockBalanceService : ItemStockBalanceService
{
    private readonly ItemStockBalanceRepository _repo;

    public temStockBalanceService(ItemStockBalanceRepository repo)
    {
        _repo = repo;
    }
}
