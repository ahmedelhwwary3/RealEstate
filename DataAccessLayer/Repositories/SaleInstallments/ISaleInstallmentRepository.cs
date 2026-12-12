using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;

namespace RepositoryLayer.Repositories.SaleInstallments
{
    public interface ISaleInstallmentRepository : IRepository<SaleInstallment>
    {
        Task<List<SaleContractInstallmentItemResponse>> GetInstallmentsBySaleContractIdAsync(long saleContractId);
        Task<GetPeriodResponse?> GetPeriodAsync(GetSaleInstallmentsPeriodRequest request);
        Task<long?> GetUnpaidInstallmentIdByApartmentIdAsync(long apartmentId);
    }
}
