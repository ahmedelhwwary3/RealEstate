namespace BusinessLayer.SaleInstallment;

using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;

public interface ISaleInstallmentService
{
    List<SearchSaleInstallmentItemResponse> SearchInstallmentsBySaleContractId(SearchSaleInstallmentsRequest request);
    GetPeriodResponse? GetPeriod(GetSaleInstallmentsPeriodRequest request);
}
