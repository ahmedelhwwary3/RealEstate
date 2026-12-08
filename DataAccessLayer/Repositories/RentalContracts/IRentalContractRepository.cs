using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.RentalContracts.DTOs;

namespace RepositoryLayer.Repositories.RentalContracts
{
    public interface IRentalContractRepository : IRepository<RentalContract>
    {
        Task<List<RentalContractItemResponse>> SearchRentalContractsAsync(SearchRentalInstallmentsRequest request);
        Task<GetRentalContractByIdResponse?> GetContractByIdAsync(long rentalContractId);
        Task<GetRentalContractActionsResponse?> GetContractActionsByIdAsync(long Id);
    }
}
