using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.MaterialIssueItem.DTOs;

namespace RepositoryLayer.Repositories.MaterialIssueItems
{
    public interface IMaterialIssueItemRepository : IRepository< MaterialIssueItem>
    {
         List<MaterialIssueItemResponse> SearchItems(SearchMaterialIssueItemsRequest request);
        GetPeriodResponse? GetPeriod(GetMaterialIssueItemsPeriodRequest request);
    }
}
