using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Purchases.DTOs;
using Microsoft.EntityFrameworkCore;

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
                .AsNoTracking()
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

        public long? GetItemId(long purchaseItemId)
        {
            return Context.PurchaseInvoiceItems
                .AsNoTracking()
                .Where(i => i.PurchaseInvoiceItemId == purchaseItemId)
                .Select(i => i.ItemId)
                .SingleOrDefault();
        }

        public GetPeriodResponse? GetPeriod(GetPurchasedItemsPeriodRequest request)
        {
            return Context.PurchaseInvoiceItems
                 .AsNoTracking()
                 .Where(i =>
            (request.Category == null ||
             i.Item.Category == request.Category) &&

            (string.IsNullOrEmpty(request.SearchText) ||
             i.PurchaseInvoice.SupplierInvoiceNumber.Contains(request.SearchText) ||
             i.Item.ItemName.Contains(request.SearchText) ||
             i.PurchaseInvoice.Person.FullName.Contains(request.SearchText) ||
             i.PurchaseInvoice.Person.Phone.Contains(request.SearchText) ||
             (i.PurchaseInvoice.Person.NationalId != null &&
              i.PurchaseInvoice.Person.NationalId.Contains(request.SearchText)) ||
             i.PurchaseInvoice.PersonId.ToString().Contains(request.SearchText)
            ))
        .GroupBy(i => 1)
        .Select(g => new GetPeriodResponse
        {
            MinDate = g.Min(i => i.PurchaseInvoice.InvoiceDate),
            MaxDate = g.Max(i => i.PurchaseInvoice.InvoiceDate)
        })
        .FirstOrDefault();
        }
    }
}
