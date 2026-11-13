using RepositoryLayer.Repositories.ItemStockBalances;

namespace BusinessLayer.ItemStockBalances;

public class ItemStockBalanceService : IItemStockBalanceService
{
    private readonly ItemStockBalanceRepository _repo;

    public ItemStockBalanceService(ItemStockBalanceRepository repo)
    {
        _repo = repo;
    }
}
