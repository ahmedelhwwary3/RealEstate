using RepositoryLayer.Repositories.VwSupplierBalances;

namespace BusinessLayer.VwSupplierBalances;

public class VwSupplierBalanceService : IVwSupplierBalanceService
{
    private readonly IVwSupplierBalanceRepository _repo;

    public VwSupplierBalanceService(IVwSupplierBalanceRepository repo)
    {
        _repo = repo;
    }
}
