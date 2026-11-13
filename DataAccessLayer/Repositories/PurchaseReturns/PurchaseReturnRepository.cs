using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.PurchaseReturns
{
    public class PurchaseReturnRepository : Repository<PurchaseReturn>, IPurchaseReturnRepository
    {
        public PurchaseReturnRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
