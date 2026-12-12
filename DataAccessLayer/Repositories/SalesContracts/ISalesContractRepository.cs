using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SalesContracts.DTOs;

namespace RepositoryLayer.Repositories.SalesContracts
{
    public interface ISalesContractRepository : IRepository<SalesContract>
    {
        Task<List<SaleContractItemResponse>> SearchSalesContractsInPeriodAsync(SearchSalesContractsRequest searchRequest);
        Task<GetPeriodResponse?> GetPeriodAsync(GetSaleContractsPeriondRequest request);
        Task<SalesContract?> GetWithRecieptAndInstallmentsAsync(long Id);
        Task<GetContractByIdResponse?> GetContractByIdAsync(long Id); 
        Task<GetSaleContractWithInstallmentsResponse?> GetContractWithInstallmentsAsync(long saleContractId);
        Task<long?> GetUnpaidCashContractIdByApartmentIdAsync(long apartmentId);
        Task<long?> GetUnpaidDownPaymentContractIdByApartmentIdAsync(long apartmentId);
    }
}
