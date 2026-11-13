using DataAccessLayer;
using DataAccessLayer.Entities;

namespace RepositoryLayer.Repositories.PurchaseInvoices
{
    public class PurchaseInvoiceRepository : Repository<PurchaseInvoice>, IPurchaseInvoiceRepository
    {
        public PurchaseInvoiceRepository(RealEstateDbContext context) : base(context)
        {
        }
    }
}
