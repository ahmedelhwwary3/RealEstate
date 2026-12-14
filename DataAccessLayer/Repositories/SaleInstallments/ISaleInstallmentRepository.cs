using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Expenses.DTOs;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;

namespace RepositoryLayer.Repositories.SaleInstallments
{
    public interface ISaleInstallmentRepository : IRepository<SaleInstallment>
    {
        List<SaleContractInstallmentItemResponse> GetInstallmentsBySaleContractId(long saleContractId);
        GetPeriodResponse? GetPeriod(GetSaleInstallmentsPeriodRequest request);
        long? GetUnpaidInstallmentIdByApartmentId(long apartmentId);
    }
}
