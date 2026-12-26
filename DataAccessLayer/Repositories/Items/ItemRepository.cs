using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Items.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.Items
{
    public class ItemRepository : Repository<DataAccessLayer.Entities.Item>, IItemRepository
    {
        public ItemRepository(RealEstateDbContext context) : base(context)
        {
        }

        public bool ExistsByName(string name)
        {
            return Context.Items
                .Where(i => i.ItemName == name)
                .Any();
        }

        public List<AvailableForPurchaseItemResponse> SearchAvailableForPurchaseItems(SearchAvailableItemsRequest request)
        {
            return Context.Items
                .AsNoTracking()
                .Where(i => i.IsActive &&
                (request.Category==null||i.Category==request.Category)&&
                (string.IsNullOrEmpty(request.ItemName)||i.ItemName.Contains(request.ItemName)))
                .Select(i => new AvailableForPurchaseItemResponse
                {
                    Category = i.Category,
                    Unit = i.Unit,
                    ItemId = i.ItemId,
                    ItemName = i.ItemName 
                }).ToList();
        }

        public GetItemResonse? GetItemById(long itemId)
        {
            return Context.Items
                .AsNoTracking()
                .Where(i => i.ItemId == itemId)
                .Select(i => new GetItemResonse
                {
                    Category = i.Category,
                    IsActive = i.IsActive,
                    ItemName = i.ItemName, 
                    Unit = i.Unit,
                    Notes = i.Notes
                }).SingleOrDefault();
        }

        public List<ItemResponse> SearchItems(SearchItemsRequest request)
        {
            var query = Context.Items
                .AsNoTracking()
                .Where(i =>
                    (string.IsNullOrEmpty(request.SearchText) ||
                     i.ItemName.Contains(request.SearchText))
                    &&
                    (request.Category == null || i.Category == request.Category)
                    &&
                    (request.IsActive == null || request.IsActive == i.IsActive));

            return query.Select(i => new ItemResponse
            {
                Item_Category = i.Category,
                IsActive = i.IsActive,
                ItemName = i.ItemName,
                Item_Unit = i.Unit, 
                ItemId = i.ItemId,

                MaterialIssuedItemsQuantity = i.MaterialIssueItems
                    .Sum(m => (decimal?)m.Quantity) ?? 0,

                InventoryStockQuantity =
                    (i.PurchaseInvoiceItems.Sum(m => (decimal?)m.Quantity) ?? 0)
                    -
                    (i.MaterialIssueItems.Sum(m => (decimal?)m.Quantity) ?? 0),

                PurchaseUnitCostAvg = i.PurchaseInvoiceItems
                    .Average(m => (decimal?)m.UnitCost) ?? 0,

                PurchaseUnitCostMax = i.PurchaseInvoiceItems
                    .Max(m => (decimal?)m.UnitCost) ?? 0,

                PurchaseUnitCostMin = i.PurchaseInvoiceItems
                    .Min(m => (decimal?)m.UnitCost) ?? 0

            })
            .OrderBy(i => i.ItemName)
            .ThenBy(i => i.Item_Category)
            .ToList();
        }

        public List<AvailableForIssueItemResponse> SearchAvailableForIssueItems(SearchAvailableItemsRequest request)
        {
            var query = Context.Items
              .AsNoTracking()
              .Where(i =>
                    i.IsActive &&
                    (i.PurchaseInvoiceItems.Sum(p => (decimal?)p.Quantity) ?? 0) >
                    (i.MaterialIssueItems.Sum(m => (decimal?)m.Quantity) ?? 0) &&
                    (request.Category == null || i.Category == request.Category) &&
                    (string.IsNullOrEmpty(request.ItemName) || i.ItemName.Contains(request.ItemName)))
              .Select(i => new AvailableForIssueItemResponse
              {
                  Category = i.Category,
                  Unit = i.Unit,
                  ItemId = i.ItemId,
                  ItemName = i.ItemName,
                  UnitCostAverage = (decimal?)i.PurchaseInvoiceItems.Average(i => i.UnitCost)??0,
                  Quantity = (decimal?)i.PurchaseInvoiceItems.Sum(p => p.Quantity) ?? 0 - (decimal?)i.MaterialIssueItems.Sum(p => p.Quantity) ?? 0
              });

            var sql = query.ToQueryString();
            Console.WriteLine(sql);

            var result = query.ToList();
            return result;
        }
    }
}
