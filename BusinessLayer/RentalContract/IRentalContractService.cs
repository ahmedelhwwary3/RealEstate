using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.RentalContracts.DTOs;

namespace BusinessLayer.RentalContract;

public interface IRentalContractService
{
    Task<List<RentalContractItemResponse>> SearchRentalContractsAsync(SearchRentalInstallmentsRequest request);
    Task<GetRentalContractByIdResponse?> GetContractByIdAsync(long rentalContractId);
    Task<IsSuccessAddResponse> AddAsync(AddRentalContractRequest request);
    Task<IsSuccessResponse> UpdateAsync(UpdateRentalContractRequest request);
    Task<GetRentalContractActionsResponse?> GetContractActionDataByIdAsync(long Id); 
    Task<IsSuccessResponse> DeliverApartmentAsync(DeliverRentalContarctApartmentRequest request);
    Task<IsSuccessResponse> SettleDepositAsync(RentalContractDepositSettlementRequest request);
    Task<IsSuccessResponse> ReturnApartmentAsync(ReturnRentalContractRequest request);
    Task<IsSuccessResponse> TerminateAsync(TerminateRentalContarctRequest request);
}
