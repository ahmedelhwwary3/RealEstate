using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.MaterialIssueItem.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.MaterialIssueItems
{
    public class MaterialIssueItemRepository : Repository<MaterialIssueItem>, IMaterialIssueItemRepository
    {
        public MaterialIssueItemRepository(RealEstateDbContext context) : base(context)
        {
        }

        public GetPeriodResponse? GetPeriod(GetMaterialIssueItemsPeriodRequest request)
        {
            return Context.MaterialIssueItems
                .AsNoTracking()
                .Where(i => (
            (request.BuildingId == null || i.MaterialIssue.BuildingId == request.BuildingId) &&
            (request.ApartmentId == null || i.MaterialIssue.ApartmentId == request.ApartmentId)) &&
            (string.IsNullOrEmpty(request.SearchText) || i.Item.ItemName.Contains(request.SearchText)
            //|| i.MaterialIssue.Apartment.ApartmentNumber.Contains(request.SearchText)
            ))
                .GroupBy(i => 1)
                .Select(g => new GetPeriodResponse
                {
                    MinDate = g.Min(i => i.MaterialIssue.IssueDate),
                    MaxDate = g.Max(i => i.MaterialIssue.IssueDate)
                }).FirstOrDefault();
        }

        public List<MaterialIssueItemResponse> SearchItems(SearchMaterialIssueItemsRequest request)
        {

            var query = Context.MaterialIssueItems
                .Where(i =>
                    (string.IsNullOrEmpty(request.SearchText) || i.Item.ItemName.Contains(request.SearchText)
                    //||   i.MaterialIssue.Apartment.ApartmentNumber.Contains(request.SearchText)
                    ) &&

                    (request.BuildingId == null || i.MaterialIssue.BuildingId == request.BuildingId) &&
                    (request.ApartmentId == null || i.MaterialIssue.ApartmentId == request.ApartmentId) &&
                    (request.MinDate == null || i.MaterialIssue.IssueDate >= request.MinDate) &&
                    (request.MaxDate == null || i.MaterialIssue.IssueDate <= request.MaxDate))
                .Select(i => new MaterialIssueItemResponse
                {
                    ItemId = i.ItemId,
                    UnitCost = i.UnitCost,
                    TotalCost = i.UnitCost * i.Quantity,
                    Quantity = i.Quantity,
                    MaterialIssueId = i.MaterialIssueId,
                    BuildingId = i.MaterialIssue.BuildingId,
                    ApartmentId = i.MaterialIssue.ApartmentId,
                    ApartmentNumber = i.MaterialIssue.Apartment.ApartmentNumber,
                    BuildingName = i.MaterialIssue.Building.BuildingName,
                    IssueDate = i.MaterialIssue.IssueDate,
                    Notes = i.MaterialIssue.Notes,
                    ItemName = i.Item.ItemName
                })
                .OrderByDescending(i => i.MaterialIssueId)
                .ThenBy(i => i.ItemName);

            //Console.Write(query.ToQueryString());
            return query.ToList();
        }
    }
}
