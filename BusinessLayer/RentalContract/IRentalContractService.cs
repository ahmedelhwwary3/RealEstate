using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.SalesContracts.DTOs;

namespace BusinessLayer.RentalContract;

public interface IRentalContractService
{
    List<RentalContractItemResponse> SearchRentalContracts(SearchRentalInstallmentsRequest request);
    GetRentalContractByIdResponse? GetContractById(long rentalContractId);
    IsSuccessAddResponse Add(AddRentalContractRequest request);
    IsSuccessResponse Update(UpdateRentalContractRequest request);
    GetRentalContractActionDataResponse? GetContractActionDataById(long Id);
    IsSuccessResponse DeliverApartment(DeliverRentalContarctApartmentRequest request);
    IsSuccessResponse SettleDeposit(RentalContractDepositSettlementRequest request);
    IsSuccessResponse ReturnApartment(ReturnRentalContractRequest request);
    IsSuccessResponse Terminate(TerminateRentalContarctRequest request);
    IsSuccessResponse DeleteWithRecieptsAndInstalllments(long rentalContractId,long userId);
    enRentalContractStatus? GetContractStatus(long rentalContractId);
    GetRentalContractWithInstallmentsResponse? GetContractWithInstallments(long rentalContractId);
    GetDepositsSummaryResponse? GetDepositsSummary();
    bool HasDueAmount(long rentalContractId);
    bool HasDepositAnyPayment(long rentalContractId);
    decimal GetDepositPaidAmount(long rentalContractId);
}
