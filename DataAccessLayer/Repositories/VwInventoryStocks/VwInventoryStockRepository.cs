using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.VwInventoryStocks
{
    public class VwInventoryStockRepository : Repository<VwInventoryStock>, IVwInventoryStockRepository
    {
        public VwInventoryStockRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
