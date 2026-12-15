using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.RentalInstallments.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.RentalContracts
{
    public class RentalContractRepository : Repository<RentalContract>, IRentalContractRepository
    {
        public RentalContractRepository(RealEstateDbContext context) : base(context)
        {
        }

        public GetRentalContractByIdResponse? GetContractById(long rentalContractId)
        {
            return Context.RentalContracts
                .Where(c => c.RentalContractId == rentalContractId)
                .Select(c =>new GetRentalContractByIdResponse
                {
                    Notes= c.Notes,
                    FirstDueDate= c.FirstDueDate,
                    DurationMonths=c.DurationMonths,
                    ApartmentId = c.ApartmentId,
                    ContractDate =  c.ContractDate, 
                    SecurityDepositAgreed = c.SecurityDepositAgreed, 
                    StartDate = c.StartDate,
                    RentAmount = c.RentAmount,
                    EndDate = c.EndDate , 
                    BuildingId=c.Apartment.BuildingId,
                    IsDelivered=c.DeliveryDate!=null
                })
                .SingleOrDefault();
        }

        public GetRentalContractActionDataResponse? GetContractActionDataById(long Id)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            return Context.RentalContracts
                .Where(c => c.RentalContractId == Id)
                .Select(c => new GetRentalContractActionDataResponse
                {
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    ContractDate = c.ContractDate, 
                    ApartmentNumber = c.Apartment.ApartmentNumber,
                    BuildingName = c.Apartment.Building.BuildingName,
                    Status = c.ReturnDate != null ? enRentalContractStatus.Returned :
                      c.EndDate <= today ? enRentalContractStatus.Expired :
                      c.ActualTerminationDate != null ? enRentalContractStatus.Terminated :
                      c.DeliveryDate != null ? enRentalContractStatus.Active :
                      enRentalContractStatus.Upcoming
                })
                .SingleOrDefault();
        }

        public List<RentalContractItemResponse> SearchRentalContracts(SearchRentalInstallmentsRequest request)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var query = Context.RentalContracts
                .Where(c =>
            (request.BuildingId == null || c.Apartment.BuildingId == request.BuildingId) &&

            (string.IsNullOrEmpty(request.SearchText) ||
            c.Person.FullName.Contains(request.SearchText)) ||
            c.Person.Phone.Contains(request.SearchText) ||
            c.Apartment.ApartmentNumber.Contains(request.SearchText) ||
            c.RentalContractId.ToString().Contains(request.SearchText));

            query = request.ContractStatus switch
            {
                enRentalContractStatus.DepositSettled => query.Where(c => c.DepositSettlementDate != null),
                enRentalContractStatus.Returned => query.Where(c => c.ReturnDate != null && c.DepositSettlementDate == null),
                enRentalContractStatus.Terminated => query.Where(c => c.ActualTerminationDate != null && c.DepositSettlementDate == null && c.ReturnDate == null),
                enRentalContractStatus.Active => query.Where(c => c.DeliveryDate != null && c.DepositSettlementDate == null && c.ReturnDate == null && c.ActualTerminationDate == null),
                enRentalContractStatus.Upcoming => query.Where(c => c.DeliveryDate != null && c.DepositSettlementDate == null && c.ReturnDate == null && c.ActualTerminationDate == null),
                _ => query
            };

            return query.Select(c => new RentalContractItemResponse
            {
                ApartmentId=c.ApartmentId,
                PersonId = c.PersonId,
                PersonName = c.Person.FullName,
                BuildingName = c.Apartment.Building.BuildingName,
                BuildingId = c.Apartment.BuildingId,
                ApartmentNumber = c.Apartment.ApartmentNumber,
                RentalContractId = c.RentalContractId,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                SecurityDepositAgreed = c.SecurityDepositAgreed,
                RentAmount = c.RentAmount,
                MonthlyInstallmentsCount = c.RentalInstallments.Count(),
                TotalPaidAmount = c.ReceiptAllocations.Sum(r => r.Amount) + c.RentalInstallments.SelectMany(i => i.ReceiptAllocations).Sum(a => a.Amount),

                RentalContractStatus = c.DepositSettlementDate != null ? enRentalContractStatus.DepositSettled :
                c.ReturnDate != null ? enRentalContractStatus.Returned :
                c.EndDate <= today ? enRentalContractStatus.Expired :
                c.ActualTerminationDate != null ? enRentalContractStatus.Terminated :
                c.DeliveryDate != null ? enRentalContractStatus.Active :
                enRentalContractStatus.Upcoming
            })
            .OrderBy(c => c.StartDate)
            .ThenBy(c => c.BuildingName)
            .ThenBy(c => c.PersonName)
            .ToList();
        }

        public RentalContract? GetWithRecieptAndInstallments(long rentalContractId)
        {
            return Context.RentalContracts
                .Where(c => c.RentalContractId == rentalContractId)
                .Include(c => c.RentalInstallments)
                .Include(c => c.ReceiptAllocations)
                .ThenInclude(c => c.Receipt)
                .SingleOrDefault();
        }

        public enRentalContractStatus? GetContractStatus(long rentalContractId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            return Context.RentalContracts
                .Where(c => c.RentalContractId == rentalContractId)
                .Select(c => new
                {
                    Contract = c,

                    TotalRentPaid = c.ReceiptAllocations
                        .Where(a => a.AllocationType == enReceiptAllocationType.RentalInstallment)
                        .Sum(a => a.Amount),

                    TotalDepositPaid = c.ReceiptAllocations
                        .Where(a => a.AllocationType == enReceiptAllocationType.RentalDeposit)
                        .Sum(a => a.Amount)
                })
                .Select(x =>
                    x.Contract.DepositSettlementDate != null ? enRentalContractStatus.DepositSettled

                    : x.Contract.ReturnDate != null
                        ? enRentalContractStatus.Returned

                    : x.Contract.ActualTerminationDate != null
                        ? enRentalContractStatus.Terminated

                    : x.Contract.EndDate <= today &&
                      x.TotalRentPaid < x.Contract.RentAmount * x.Contract.DurationMonths
                        ? enRentalContractStatus.Expired

                    : x.Contract.DeliveryDate != null &&
                      x.TotalDepositPaid >= x.Contract.SecurityDepositAgreed
                        ? enRentalContractStatus.Active

                    : enRentalContractStatus.Upcoming
                )
                .SingleOrDefault();
        }

        public GetRentalContractWithInstallmentsResponse? GetContractWithInstallments(long rentalContractId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            return Context.RentalContracts
                .Where(c => c.RentalContractId == rentalContractId)
                .Select(c => new GetRentalContractWithInstallmentsResponse
                {
                    ApartmentId = c.ApartmentId,
                    ApartmentNumber = c.Apartment.ApartmentNumber,
                    BuildingId = c.Apartment.BuildingId,
                    BuildingName = c.Apartment.Building.BuildingName,
                    ActualTerminationDate = c.ActualTerminationDate,
                    DeliveryDate = c.DeliveryDate,
                    DepositSettlementDate = c.DepositSettlementDate,
                    DepositRefundedAmount= c.DepositRefundedAmount,
                    ReturnDate = c.ReturnDate,
                    SecurityDepositAgreed = c.SecurityDepositAgreed,
                    Notes = c.Notes,
                    FirstDueDate = c.FirstDueDate,
                    DurationMonths = c.DurationMonths,
                    ContractDate = c.ContractDate,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    CustomerName = c.Person.FullName,
                    TotalDueAmount = c.RentalInstallments.Select(i => i.Amount).Sum(),
                    TotalPaid = c.RentalInstallments.SelectMany(i => i.ReceiptAllocations).Select(a => a.Amount).Sum(),
                    RentAmount = c.RentAmount,
                    Status = c.DepositSettlementDate != null ? enRentalContractStatus.DepositSettled :
                         c.ReturnDate != null ? enRentalContractStatus.Returned :
                         c.EndDate <= today ? enRentalContractStatus.Expired :
                         c.ActualTerminationDate != null ? enRentalContractStatus.Terminated :
                         c.DeliveryDate != null ? enRentalContractStatus.Active :
                         enRentalContractStatus.Upcoming,

                    Installments = c.RentalInstallments.Select(i =>
                    new RentalContractInstallmentItemResponse
                    {
                        DueAmount = i.Amount,
                        PaidAmount = i.ReceiptAllocations.Select(a => a.Amount).Sum(),
                        DueDate = i.DueDate,
                        InstallmentNumber = i.InstallmentNumber,
                        PeriodStartDate = i.PeriodStartDate,
                        PeriodEndDate = i.PeriodEndDate,
                        PayStatus =
                             i.ReceiptAllocations.Sum(r => r.Amount) >= i.Amount
                                 ? enInstallmentPaymentStatus.Paid

                             : i.DueDate >= today ? enInstallmentPaymentStatus.Pending

                             : i.ReceiptAllocations.Sum(r => r.Amount) > 0
                                 ? enInstallmentPaymentStatus.PartiallyPaidOverdue
                                 : enInstallmentPaymentStatus.Overdue
                    }).ToList()
                })
                .SingleOrDefault();
        }

        public GetDepositsSummaryResponse? GetDepositsSummary()
        {
            return Context.RentalContracts.Select(c =>
            new GetDepositsSummaryResponse
            {
                RentalContractsCount = Context.RentalContracts.Count(),
                TotalRentalContractsDepositsAmount = Context.RentalContracts.Select(c => c.SecurityDepositAgreed).Sum(),

                RefundedDepositContractsCount = Context.RentalContracts
                    .Where(c => c.DepositRefundedAmount == c.SecurityDepositAgreed).Count(),
                TotalContractsRefundedDepositsAmount = Context.RentalContracts
                    .Where(c => c.DepositRefundedAmount == c.SecurityDepositAgreed).Select(c => c.DepositRefundedAmount).Sum().Value,

                ContractsNotRefundedDepositCount = Context.RentalContracts
                    .Where(c => c.DepositRefundedAmount <= 0).Count(),
                TotalContractsNotRefundedDepositAmount = Context.RentalContracts
                    .Where(c => c.DepositRefundedAmount <= 0).Select(c => c.SecurityDepositAgreed).Sum(),

                TotalContractsPartiallyRefundedDepositAmount = Context.RentalContracts
                    .Where(c => c.DepositRefundedAmount < c.SecurityDepositAgreed).Select(c => c.DepositRefundedAmount).Sum().Value,

                ContractsPartiallyRefundedDepositCount = Context.RentalContracts
                    .Where(c => c.DepositRefundedAmount < c.SecurityDepositAgreed).Count(),
            }).FirstOrDefault();
        }

        public long? GetUnpaidDepositContractIdByApartmentId(long apartmentId)
        {
            return Context.RentalContracts
                .Where(c => c.ApartmentId == apartmentId && 
                c.ReceiptAllocations.Where(a=>a.AllocationType==enReceiptAllocationType.RentalDeposit).Select(a=>a.Amount).Sum()<c.SecurityDepositAgreed)
                .OrderBy(c=>c.FirstDueDate)
                .Select(c => c.RentalContractId)
                .SingleOrDefault();
        }
    }
}
