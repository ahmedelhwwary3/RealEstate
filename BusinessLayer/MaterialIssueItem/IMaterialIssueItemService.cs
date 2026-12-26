using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.MaterialIssueItem.DTOs;

namespace BusinessLayer.MaterialIssueItem;

public interface IMaterialIssueItemService
{
    List<MaterialIssueItemResponse> SearchItems(SearchMaterialIssueItemsRequest request);
    GetPeriodResponse? GetPeriod(GetMaterialIssueItemsPeriodRequest request);
}
