using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Enums;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.RentalInstallments
{
    public class RentalInstallmentRepository : Repository<RentalInstallment>, IRentalInstallmentRepository
    {
        public RentalInstallmentRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<long?> GetUnpaidInstallmentIdByApartmentIdAsync(long apartmentId)
        {
            return await Context.RentalInstallments
                .Where(i => i.RentalContract.ApartmentId == apartmentId &&
                i.ReceiptAllocations.Where(a=>a.AllocationType==enReceiptAllocationType.RentalInstallment).Select(a => a.Amount).Sum() < i.Amount)
                .OrderBy(i => i.DueDate)
                .Select(i => i.RentalInstallmentId)
                .FirstOrDefaultAsync();
        }

        public async Task<List<RentalInstallmentInPeriodItemResponse>> SearchInstallmentsInPeriodAsync(SearchRentalInstallmentsInPeriodRequest request)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var query = Context.RentalInstallments.Where(i =>
            (request.BuildingId == null || i.RentalContract.Apartment.BuildingId == request.BuildingId) &&
            (request.MinDate == null || i.PeriodStartDate >= request.MinDate) &&
            (request.MaxDate == null || i.PeriodStartDate <= request.MaxDate) &&

            (string.IsNullOrEmpty(request.SearchText) ||
            i.RentalContract.PersonId.ToString().Contains(request.SearchText) ||
            i.RentalContract.Person.FullName.Contains(request.SearchText) ||
            i.RentalContract.Person.NationalId.Contains(request.SearchText) ||
            i.RentalContract.Apartment.ApartmentNumber.Contains(request.SearchText) ||
            i.RentalContract.RentalContractId.ToString().Contains(request.SearchText)));

            query = request.InstallmentStatus switch
            {
                enInstallmentPaymentStatus.Paid => query.Where(i => i.ReceiptAllocations.Select(a => a.Amount).Sum() >= i.Amount),

                enInstallmentPaymentStatus.Overdue =>
                query.Where(i => i.ReceiptAllocations.Select(a => a.Amount).Sum() == 0 && i.DueDate <= today),

                enInstallmentPaymentStatus.PartiallyPaidOverdue =>
                query.Where(i => i.ReceiptAllocations.Select(a => a.Amount).Sum() > 0 && i.DueDate <= today),

                enInstallmentPaymentStatus.PartiallyPaid => query.Where(i => i.ReceiptAllocations.Select(a => a.Amount).Sum() > 0 && i.DueDate > today),

                enInstallmentPaymentStatus.Pending => query.Where(i => i.ReceiptAllocations.Select(a => a.Amount).Sum() == 0 && i.DueDate > today),
                _ => query
            };

            return await query.Select(i =>
            new RentalInstallmentInPeriodItemResponse
            {
                Amount = i.Amount,
                BuildingId = i.RentalContract.Apartment.BuildingId,
                BuildingName = i.RentalContract.Apartment.Building.BuildingName,
                DueDate = i.DueDate,
                InstallmentNumber = i.InstallmentNumber,
                PeriodEndDate = i.PeriodEndDate,
                PeriodStartDate = i.PeriodStartDate,
                PersonId = i.RentalContract.PersonId,
                PersonName = i.RentalContract.Person.FullName,
                RentalContractId = i.RentalContractId,
                RentalInstallmentId = i.RentalInstallmentId,
                Status = i.ReceiptAllocations.Select(a => a.Amount).Sum() >= i.Amount ? enInstallmentPaymentStatus.Paid :
                i.ReceiptAllocations.Select(a => a.Amount).Sum() > 0 ? (i.DueDate > today ? enInstallmentPaymentStatus.PartiallyPaid : enInstallmentPaymentStatus.PartiallyPaidOverdue) :
                i.DueDate > today ? enInstallmentPaymentStatus.Pending : enInstallmentPaymentStatus.Overdue
            }).ToListAsync();

        }
    }
}
