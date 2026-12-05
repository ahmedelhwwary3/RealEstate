using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SalesContracts.DTOs;

namespace RepositoryLayer.Repositories.SalesContracts
{
    public interface ISalesContractRepository : IRepository<SalesContract>
    {
        Task<List<SaleContractItemResponse>> SearchSalesContractsInPeriodAsync(SearchSalesContractsRequest searchRequest);
        Task<GetSaleContractsPeriodResponse?> GetPeriodAsync(GetSaleContractsPeriondRequest request);
        Task<SalesContract?> GetWithRecieptAndInstallmentsAsync(long Id);
        Task<GetContractByIdResponse?> GetContractByIdAsync(long Id); 
        Task<GetSaleContractWithInstallmentsResponse?> GetContractWithInstallmentsAsync(long saleContractId);
    }
}
