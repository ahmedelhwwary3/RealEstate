

using DataAccessLayer.Repositories.RentalContracts.DTOs;
using RepositoryLayer.Repositories.RentalContracts;

namespace BusinessLayer.RentalContract;

public class RentalContractService : IRentalContractService
{
    private readonly IRentalContractRepository _repo;

    public RentalContractService(IRentalContractRepository repo)
    {
        _repo = repo;
    }

    public async Task<GetRentalContractByIdResponse?> GetContractByIdAsync(long rentalContractId)
    {
        return await _repo.GetContractByIdAsync(rentalContractId);
    
    }

    public async Task<List<RentalContractItemResponse>> SearchRentalContractsAsync(SearchRentalInstallmentsRequest request)
    {
        return await _repo.SearchRentalContractsAsync(request);
    }
}
