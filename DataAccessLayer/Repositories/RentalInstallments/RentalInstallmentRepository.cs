using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using DataAccessLayer.Enums;
using Microsoft.EntityFrameworkCore;
using DataAccessLayer.DTOs;

namespace RepositoryLayer.Repositories.RentalInstallments
{
    public class RentalInstallmentRepository : Repository<RentalInstallment>, IRentalInstallmentRepository
    {
        public RentalInstallmentRepository(RealEstateDbContext context) : base(context)
        {
        }

        public GetPeriodResponse? GetPeriod(GetRentalInstallmentPeriodRequest request)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var query = Context.RentalInstallments.Where(i =>
           (request.BuildingId == null || i.RentalContract.Apartment.BuildingId == request.BuildingId) &&
           (string.IsNullOrEmpty(request.SearchText) ||
           i.RentalContractId.ToString().Contains(request.SearchText) ||
           i.RentalContract.PersonId.ToString().Contains(request.SearchText) ||
           i.RentalContract.Person.FullName.Contains(request.SearchText) ||
           i.RentalContract.Person.Phone.Contains(request.SearchText)));

            query = request.PaymentStatus switch
            {
                enInstallmentPaymentStatus.Paid => query.Where(i => i.ReceiptAllocations.Sum(a => a.Amount) >= i.Amount),
                  
                enInstallmentPaymentStatus.PartiallyPaidOverdue => query.Where(i => i.ReceiptAllocations.Sum(a => a.Amount) < i.Amount && i.ReceiptAllocations.Sum(a => a.Amount) > 0 && i.DueDate <= today),

                enInstallmentPaymentStatus.Pending => query.Where(i => i.DueDate > today),

                enInstallmentPaymentStatus.Overdue => query.Where(i => i.ReceiptAllocations.Sum(a => a.Amount) == 0 && i.DueDate <= today),

                _=>query
            };

            return query
            .GroupBy(i => 1)
            .Select(g => new GetPeriodResponse
            {
                MaxDate = g.Max(i => i.PeriodEndDate),
                MinDate = g.Min(i => i.PeriodStartDate)
            })
            .FirstOrDefault();
        }

        public long? GetUnpaidInstallmentIdByApartmentId(long apartmentId)
        {
            return Context.RentalInstallments
                .Where(i => i.RentalContract.ApartmentId == apartmentId &&
                i.ReceiptAllocations.Where(a=>a.AllocationType==enReceiptAllocationType.RentalInstallment).Select(a => a.Amount).Sum() < i.Amount)
                .OrderBy(i => i.DueDate)
                .Select(i => i.RentalInstallmentId)
                .FirstOrDefault();
        }

        public long? GetUnsettledDepositContractIdByApartmentId(long apartmentId)
        {
            return Context.RentalContracts
                .Where(i => i.ApartmentId == apartmentId && i.DepositSettlementDate == null)
                .OrderBy(i=>i.DepositSettlementDate)
                .Select(i => i.RentalContractId)
                .FirstOrDefault();
        }

        public List<RentalInstallmentInPeriodItemResponse> SearchInstallmentsInPeriod(SearchRentalInstallmentsInPeriodRequest request)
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

                enInstallmentPaymentStatus.Pending => query.Where(i => i.DueDate > today),
                _ => query
            };

            return query.Select(i =>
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
                PaidAmount = i.ReceiptAllocations.Sum(a => a.Amount),
                ApartmentId = i.RentalContract.ApartmentId,
                PayingStatus = i.ReceiptAllocations.Select(a => a.Amount).Sum() >= i.Amount ? enInstallmentPaymentStatus.Paid :
                i.DueDate > today ? enInstallmentPaymentStatus.Pending: 
                i.ReceiptAllocations.Sum(a => a.Amount) > 0 ? enInstallmentPaymentStatus.PartiallyPaidOverdue : enInstallmentPaymentStatus.Overdue 
            }).ToList();

        }
    }
}
