using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;

namespace BusinessLayer.SalesContract;

public interface ISalesContractService
{
    Task<List<SaleContractItemResponse>> SearchSalesContractsInPeriodAsync(SearchSalesContractsRequest request);
    Task<GetPeriodResponse?> GetPeriodAsync(GetSaleContractsPeriondRequest request);
    Task<IsSuccessResponse> DeleteWithRecieptsAndInstalllmentsAsync(long Id,long userId);
    Task<IsSuccessAddResponse>AddAsync(AddSaleContractRequest request);
    Task<IsSuccessResponse> UpdateAsync(UpdateSaleContractRequest request);
    Task<GetContractByIdResponse?> GetContractByIdAsync(long Id);
    Task<GetSaleContractWithInstallmentsResponse?> GetContractWithInstallmentsAsync(long saleContractId);
}
