using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.ItemStockBalances
{
    public class ItemStockBalanceRepository : Repository<ItemStockBalance>, IItemStockBalanceRepository
    {
        public ItemStockBalanceRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
