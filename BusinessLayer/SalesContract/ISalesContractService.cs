using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.DTOs;

namespace BusinessLayer.SalesContract;

public interface ISalesContractService
{
    List<SaleContractItemResponse> SearchSalesContractsInPeriod(SearchSalesContractsRequest request);
    GetPeriodResponse? GetPeriod(GetSaleContractsPeriondRequest request);
    IsSuccessResponse DeleteWithRecieptsAndInstalllments(long Id,long userId);
    IsSuccessAddResponse Add(AddSaleContractRequest request);
    IsSuccessResponse Update(UpdateSaleContractRequest request);
    GetContractByIdResponse? GetContractById(long Id);
    GetSaleContractWithInstallmentsResponse? GetContractWithInstallments(long saleContractId);
    bool  HasDueAmount(long saleContractId);
}
