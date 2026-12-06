namespace BusinessLayer.SaleInstallment;

using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;

public interface ISaleInstallmentService
{
    Task<List<SearchSaleInstallmentItemResponse>> SearchInstallmentsBySaleContractIdAsync(SearchSaleInstallmentsRequest request);
    Task<GetPeriodResponse?> GetPeriodAsync(GetSaleInstallmentsPeriodRequest request);
}
