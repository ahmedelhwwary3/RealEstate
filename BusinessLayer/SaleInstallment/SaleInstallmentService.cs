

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

    public async Task<GetPeriodResponse?> GetPeriodAsync(GetSaleInstallmentsPeriodRequest request)
    {
        return await _repo.GetPeriodAsync(request);
    }

    public async Task<List<SearchSaleInstallmentItemResponse>> SearchInstallmentsBySaleContractIdAsync(SearchSaleInstallmentsRequest request)
    {
        return await _query.SearchInstallmentsBySaleContractIdAsync(request);
    }
}
