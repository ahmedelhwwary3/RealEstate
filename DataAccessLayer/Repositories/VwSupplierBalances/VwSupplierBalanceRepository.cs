using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.VwSupplierBalances
{
    public class VwSupplierBalanceRepository : Repository< VwSupplierBalance>, IVwSupplierBalanceRepository
    {
        public VwSupplierBalanceRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
