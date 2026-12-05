using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;

namespace BusinessLayer.SalesContract;

public interface ISalesContractService
{
    Task<List<SaleContractItemResponse>> SearchSalesContractsInPeriodAsync(SearchSalesContractsRequest request);
    Task<GetSaleContractsPeriodResponse?> GetPeriodAsync(GetSaleContractsPeriondRequest request);
    Task<IsSuccessResponse> DeleteWithRecieptsAndInstalllmentsAsync(long Id);
    Task<IsSuccessAddResponse>AddAsync(AddSaleContractRequest request);
    Task<IsSuccessResponse> UpdateAsync(UpdateSaleContractRequest request);
    Task<GetContractByIdResponse?> GetContractByIdAsync(long Id);
    Task<GetSaleContractWithInstallmentsResponse?> GetContractWithInstallmentsAsync(long saleContractId);
}
