using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;

namespace RepositoryLayer.Repositories.PurchaseInvoiceItems
{
    public class PurchaseInvoiceItemRepository : Repository<PurchaseInvoiceItem>, IPurchaseInvoiceItemRepository
    {
        public PurchaseInvoiceItemRepository(RealEstateDbContext context) : base(context)
        {
        }

        public List<InvoiceItemResponse> GetInvoiceItemsByInvoiceId(long invoiceId)
        {
            return Context.PurchaseInvoiceItems
                .Where(i => i.PurchaseInvoiceId == invoiceId)
                .Select(i => new InvoiceItemResponse
                {
                    ItemId = i.ItemId,
                    ItemName = i.Item.ItemName,
                    Quantity = i.Quantity,
                    UnitCost = i.UnitCost ,
                    ItemUnit= i.Item.Unit,
                    ItemCategory=i.Item.Category
                }).ToList();
        }
    }
}
