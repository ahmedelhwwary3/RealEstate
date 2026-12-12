using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;

namespace RepositoryLayer.Repositories.RentalContracts
{
    public interface IRentalContractRepository : IRepository<RentalContract>
    {
        Task<List<RentalContractItemResponse>> SearchRentalContractsAsync(SearchRentalInstallmentsRequest request);
        Task<GetRentalContractByIdResponse?> GetContractByIdAsync(long rentalContractId);
        Task<GetRentalContractActionDataResponse?> GetContractActionDataByIdAsync(long rentalContractId);
        Task<RentalContract?> GetWithRecieptAndInstallmentsAsync(long rentalContractId);
        Task<enRentalContractStatus?> GetContractStatusAsync(long rentalContractId); 
        Task<GetRentalContractWithInstallmentsResponse?> GetContractWithInstallmentsAsync(long rentalContractId);
        Task<GetDepositsSummaryResponse?> GetDepositsSummaryAsync();
        Task<long?> GetUnpaidDepositContractIdByApartmentIdAsync(long apartmentId);
    }
}
