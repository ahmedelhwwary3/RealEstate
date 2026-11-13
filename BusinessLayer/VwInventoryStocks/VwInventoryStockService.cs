using RepositoryLayer.Repositories.VwInventoryStocks;

namespace BusinessLayer.VwInventoryStocks;

public class VwInventoryStockService : IVwInventoryStockService
{
    private readonly IVwInventoryStockRepository _repo;

    public VwInventoryStockService(IVwInventoryStockRepository repo)
    {
        _repo = repo;
    }
}
