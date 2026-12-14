

using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SaleInstallments;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using RepositoryLayer.Repositories.SaleInstallments;

namespace BusinessLayer.SaleInstallment;

public class SaleInstallmentService : ISaleInstallmentService
{
    private readonly ISaleInstallmentRepository _repo;
    private readonly ISaleInstallmentQuery _query;

    public SaleInstallmentService(
        ISaleInstallmentRepository repo,
        ISaleInstallmentQuery query)
    {
        _repo = repo;
        _query = query;
    }

    public GetPeriodResponse? GetPeriod(GetSaleInstallmentsPeriodRequest request)
    {
        return _repo.GetPeriod(request);
    }

    public List<SearchSaleInstallmentItemResponse> SearchInstallmentsBySaleContractId(SearchSaleInstallmentsRequest request)
    {
        return _query.SearchInstallmentsBySaleContractId(request);
    }
}
