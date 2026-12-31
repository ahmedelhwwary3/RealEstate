using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Items.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.Items
{
    public class ItemRepository : Repository< Item>, IItemRepository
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
                (request.Category == null || i.Category == request.Category) &&
                (string.IsNullOrEmpty(request.ItemName) || i.ItemName.Contains(request.ItemName)))
                .Select(i => new AvailableForPurchaseItemResponse
                {
                    AvailableItemCategory = i.Category,
                    Unit = i.Unit,
                    ItemId = i.ItemId,
                    ItemName = i.ItemName
                })
                .OrderBy(i=>i.AvailableItemCategory)
                .ThenBy(i=>i.ItemName)
                .ToList();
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
            var query = Context.PurchaseInvoiceItems
              .AsNoTracking()
              .Where(i =>
                    i.Item.IsActive && i.Quantity > (i.Item.MaterialIssueItems.Sum(m => (decimal?)m.Quantity) ?? 0) &&
                    (request.Category == null || i.Item.Category == request.Category) &&
                    (string.IsNullOrEmpty(request.ItemName) || i.Item.ItemName.Contains(request.ItemName)))
              .Select(i => new AvailableForIssueItemResponse
              {
                  AvailableItemCategory = i.Item.Category,
                  Unit = i.Item.Unit,
                  ItemId = i.ItemId,
                  ItemName = i.Item.ItemName,
                  UnitCost = i.UnitCost,
                  Quantity = i.Quantity,
                  PurchaseItemId=i.PurchaseInvoiceItemId
              }); 

            var result = query
                .OrderBy(i => i.AvailableItemCategory)
                .ThenBy(i => i.ItemName)
                .ToList(); ;
            return result;
        }

        public GetItemDetailsResponse? GetItemDetails(long itemId)
        {
            return Context.Items
                .Where(i => i.ItemId == itemId)
                .Select(i => new GetItemDetailsResponse
                {
                    IsActive = i.IsActive,
                    ItemName = i.ItemName,
                    Notes = i.Notes,
                    IssueCosts = (decimal?)i.MaterialIssueItems.Sum(m => m.Quantity * m.UnitCost)??0m,
                    PurchaseCosts = (decimal?)i.PurchaseInvoiceItems.Sum(m => m.LineTotal)??0m,
                    IssueQuantities = (decimal?)i.MaterialIssueItems.Sum(m => m.Quantity)??0m,
                    PurchaseQuantities = (decimal?)i.PurchaseInvoiceItems.Sum(m => m.Quantity)??0m,
                    ItemDetailsCategory = i.Category,

                    UnitDetails = new ItemUnitDetails
                    {
                        CostAVG = (decimal?)i.PurchaseInvoiceItems.Average(p => p.UnitCost)??0m,
                        CostMin = (decimal?)i.PurchaseInvoiceItems.Min(p => p.UnitCost) ?? 0m,
                        CostMax = (decimal?)i.PurchaseInvoiceItems.Max(p => p.UnitCost) ?? 0m,
                        Type = i.Unit
                    }
                })
                .SingleOrDefault();
        }
    }
}
