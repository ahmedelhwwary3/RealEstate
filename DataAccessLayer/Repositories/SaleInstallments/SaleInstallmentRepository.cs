using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.SaleInstallments
{
    public class SaleInstallmentRepository : Repository<SaleInstallment>, ISaleInstallmentRepository
    {
        public SaleInstallmentRepository(RealEstateDbContext context) : base(context)
        {
        }

        public Task<List<SaleContractInstallmentItemResponse>> GetInstallmentsBySaleContractIdAsync(long saleContractId)
        {
            return Context.SaleInstallments
                .Where(i => i.SalesContractId == saleContractId)
                .Select(i => new SaleContractInstallmentItemResponse
                {
                    InstallmentNumber = i.InstallmentNumber,
                    DueDate = i.DueDate,
                    DueAmount = i.Amount,
                    PaidAmount = i.ReceiptAllocations.Select(r => r.Amount).Sum(),

                    PaymentStatus = i.Amount == i.ReceiptAllocations.Select(r => r.Amount).Sum() ? enInstallmentStatus.Paid :
                    i.DueDate > DateOnly.FromDateTime(DateTime.UtcNow) ? i.ReceiptAllocations.Select(r => r.Amount).Sum() > 0 ? enInstallmentStatus.PartiallyPaid : enInstallmentStatus.Pending :
                    i.ReceiptAllocations.Select(r => r.Amount).Sum() > 0 ? enInstallmentStatus.PartiallyPaidOverdue : enInstallmentStatus.Overdue
                }).ToListAsync();
        }
    }
}
