using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SalesContracts.DTOs;

namespace RepositoryLayer.Repositories.SalesContracts
{
    public interface ISalesContractRepository : IRepository<SalesContract>
    {
        List<SaleContractItemResponse> SearchSalesContractsInPeriod(SearchSalesContractsRequest searchRequest);
        GetPeriodResponse? GetPeriod(GetSaleContractsPeriondRequest request);
        SalesContract? GetWithRecieptAndInstallments(long Id);
        GetContractByIdResponse? GetContractById(long Id);
        GetSaleContractWithInstallmentsResponse? GetContractWithInstallments(long saleContractId);
        long? GetUnpaidCashContractIdByApartmentId(long apartmentId);
        long? GetUnpaidDownPaymentContractIdByApartmentId(long apartmentId);
        bool HasDueAmount(long saleContractId);
    }
}
