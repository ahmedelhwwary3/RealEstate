using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.PurchaseReturnItems
{
    public class PurchaseReturnItemRepository : Repository<PurchaseReturnItem>, IPurchaseReturnItemRepository
    {
        public PurchaseReturnItemRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
