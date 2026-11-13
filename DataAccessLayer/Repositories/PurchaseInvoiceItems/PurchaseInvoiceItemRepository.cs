using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.PurchaseInvoiceItems
{
    public class PurchaseInvoiceItemRepository : Repository<PurchaseInvoiceItem>, IPurchaseInvoiceItemRepository
    {
        public PurchaseInvoiceItemRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
