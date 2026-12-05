namespace BusinessLayer.SaleInstallment;

using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;

public interface ISaleInstallmentService
{
    Task<List<SaleContractInstallmentItemResponse>> GetInstallmentsBySaleContractIdAsync(long saleContractId);
}
