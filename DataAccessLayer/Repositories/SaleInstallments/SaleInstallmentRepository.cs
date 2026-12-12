using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;

namespace RepositoryLayer.Repositories.SaleInstallments
{
    public class SaleInstallmentRepository : Repository<SaleInstallment>, ISaleInstallmentRepository
    {
        public SaleInstallmentRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<long?> GetUnpaidInstallmentIdByApartmentIdAsync(long apartmentId)
        {
            return await Context.SaleInstallments
                .Where(i => i.SalesContract.ApartmentId == apartmentId &&
                i.ReceiptAllocations.Where(a=>a.AllocationType==enReceiptAllocationType.SaleInstallment)
                .Select(a=>a.Amount).Sum()<i.Amount)
                .OrderBy(i => i.DueDate) // old one firstly
                .Select(i => i.SaleInstallmentId)
                .FirstOrDefaultAsync();

        }

        public Task<List<SaleContractInstallmentItemResponse>> GetInstallmentsBySaleContractIdAsync(long saleContractId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            return Context.SaleInstallments
                .Where(i => i.SalesContractId == saleContractId)
                .Select(i => new SaleContractInstallmentItemResponse
                {
                    InstallmentNumber = i.InstallmentNumber,
                    DueDate = i.DueDate,
                    DueAmount = i.Amount,
                    PaidAmount = i.ReceiptAllocations.Select(r => r.Amount).Sum(),

                    PaymentStatus =
                             i.ReceiptAllocations.Sum(r => r.Amount) >= i.Amount
                                 ? enInstallmentPaymentStatus.Paid

                             : i.DueDate >= today
                                 ? i.ReceiptAllocations.Sum(r => r.Amount) > 0
                                     ? enInstallmentPaymentStatus.PartiallyPaid
                                     : enInstallmentPaymentStatus.Pending

                             : i.ReceiptAllocations.Sum(r => r.Amount) > 0
                                 ? enInstallmentPaymentStatus.PartiallyPaidOverdue
                                 : enInstallmentPaymentStatus.Overdue
                }).ToListAsync();
        }

        public async Task<GetPeriodResponse?> GetPeriodAsync(GetSaleInstallmentsPeriodRequest request)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var query = Context.SaleInstallments
                .AsNoTracking()
                .Where(i =>
                (request.BuildingId == null || i.SalesContract.Apartment.BuildingId == request.BuildingId) && 
                (
                 string.IsNullOrEmpty(request.SearchText) ||
                 i.SalesContract.Person.FullName.Contains(request.SearchText) ||
                 i.SalesContract.Person.Phone.Contains(request.SearchText) ||
                 i.SalesContract.Apartment.ApartmentNumber.Contains(request.SearchText)||
                 i.SalesContract.SalesContractId.ToString().Contains(request.SearchText)
                ));

            query = request.Status switch
            {
                enInstallmentPaymentStatus.Paid =>
                    query.Where(i =>
                        i.ReceiptAllocations.Sum(r => r.Amount) >= i.Amount),

                enInstallmentPaymentStatus.PartiallyPaid =>
                    query.Where(i =>
                        i.DueDate >= today &&
                        i.ReceiptAllocations.Sum(r => r.Amount) > 0 &&
                        i.ReceiptAllocations.Sum(r => r.Amount) < i.Amount),

                enInstallmentPaymentStatus.Pending =>
                    query.Where(i =>
                        i.DueDate >= today &&
                        !i.ReceiptAllocations.Any()),

                enInstallmentPaymentStatus.PartiallyPaidOverdue =>
                    query.Where(i =>
                        i.DueDate < today &&
                        i.ReceiptAllocations.Sum(r => r.Amount) > 0 &&
                        i.ReceiptAllocations.Sum(r => r.Amount) < i.Amount),

                enInstallmentPaymentStatus.Overdue =>
                    query.Where(i =>
                        i.DueDate < today &&
                        !i.ReceiptAllocations.Any()),

                _ => query
            };

            return await query.Select(e => new GetPeriodResponse
            {
                MaxDate = query.Select(e => e.DueDate).Max(),
                MinDate = query.Select(e => e.DueDate).Min()
            }).FirstOrDefaultAsync();
        }
    }
}
