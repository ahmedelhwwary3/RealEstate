using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.SalesContracts.DTOs;

namespace BusinessLayer.RentalContract;

public interface IRentalContractService
{
    Task<List<RentalContractItemResponse>> SearchRentalContractsAsync(SearchRentalInstallmentsRequest request);
    Task<GetRentalContractByIdResponse?> GetContractByIdAsync(long rentalContractId);
    Task<IsSuccessAddResponse> AddAsync(AddRentalContractRequest request);
    Task<IsSuccessResponse> UpdateAsync(UpdateRentalContractRequest request);
    Task<GetRentalContractActionDataResponse?> GetContractActionDataByIdAsync(long Id); 
    Task<IsSuccessResponse> DeliverApartmentAsync(DeliverRentalContarctApartmentRequest request);
    Task<IsSuccessResponse> SettleDepositAsync(RentalContractDepositSettlementRequest request);
    Task<IsSuccessResponse> ReturnApartmentAsync(ReturnRentalContractRequest request);
    Task<IsSuccessResponse> TerminateAsync(TerminateRentalContarctRequest request);
    Task<IsSuccessResponse> DeleteWithRecieptsAndInstalllmentsAsync(long rentalContractId,long userId); 
    Task<enRentalContractStatus?> GetContractStatusAsync(long rentalContractId);
    Task<GetRentalContractWithInstallmentsResponse?> GetContractWithInstallmentsAsync(long rentalContractId);
    Task<GetDepositsSummaryResponse?> GetDepositsSummaryAsync();
}
