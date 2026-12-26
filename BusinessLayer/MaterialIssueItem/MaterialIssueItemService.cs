
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.MaterialIssueItem.DTOs;
using RepositoryLayer.Repositories.MaterialIssueItems;

namespace BusinessLayer.MaterialIssueItem;

public class MaterialIssueItemService : IMaterialIssueItemService
{
    private readonly IMaterialIssueItemRepository _repo;

    public MaterialIssueItemService(IMaterialIssueItemRepository repo)
    {
        _repo = repo;
    }

    public GetPeriodResponse? GetPeriod(GetMaterialIssueItemsPeriodRequest request)
    {
        return _repo.GetPeriod(request);
    }

    public List<MaterialIssueItemResponse> SearchItems(SearchMaterialIssueItemsRequest request)
    {
        return _repo.SearchItems(request);
    }
}
