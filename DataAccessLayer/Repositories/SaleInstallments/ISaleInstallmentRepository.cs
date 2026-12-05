using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;

namespace RepositoryLayer.Repositories.SaleInstallments
{
    public interface ISaleInstallmentRepository : IRepository<SaleInstallment>
    {
        Task<List<SaleContractInstallmentItemResponse>> GetInstallmentsBySaleContractIdAsync(long saleContractId);
    }
}
