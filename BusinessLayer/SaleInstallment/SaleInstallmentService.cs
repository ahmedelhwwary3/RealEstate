

using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using RepositoryLayer.Repositories.SaleInstallments;

namespace BusinessLayer.SaleInstallment;

public class SaleInstallmentService : ISaleInstallmentService
{
    private readonly ISaleInstallmentRepository _repo;

    public SaleInstallmentService(ISaleInstallmentRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<SaleContractInstallmentItemResponse>> GetInstallmentsBySaleContractIdAsync(long saleContractId)
    {
        return await _repo.GetInstallmentsBySaleContractIdAsync(saleContractId);
    }
}
