using DataAccessLayer;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.RentalContracts.DTOs;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.RentalContracts
{
    public class RentalContractRepository : Repository<RentalContract>, IRentalContractRepository
    {
        public RentalContractRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<GetRentalContractByIdResponse?> GetContractByIdAsync(long rentalContractId)
        {
            return await Context.RentalContracts
                .Where(c => c.RentalContractId == rentalContractId)
                .Select(c =>new GetRentalContractByIdResponse
                {
                    Notes= c.Notes,
                    FirstDueDate= c.FirstDueDate,
                    DurationMonths=c.DurationMonths,
                    ApartmentId = c.ApartmentId,
                    ContractDate =  c.ContractDate,
                    DeliveryDate = c.DeliveryDate,
                    DepositRefundedAmount = c.DepositRefundedAmount,
                    DepositSettlementDate = c.DepositSettlementDate,
                    SecurityDepositAgreed = c.SecurityDepositAgreed,
                    ReturnDate = c.ReturnDate,
                    StartDate = c.StartDate,
                    RentAmount = c.RentAmount,
                    EndDate = c.EndDate ,
                    ActualTerminationDate=c.ActualTerminationDate ,
                    BuildingId=c.Apartment.BuildingId
                })
                .SingleOrDefaultAsync();
        }

        public async Task<GetRentalContractActionsResponse?> GetContractActionsByIdAsync(long Id)
        {
            return await Context.RentalContracts
                .Where(c => c.RentalContractId == Id)
                .Select(c => new GetRentalContractActionsResponse
                {
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    ContractDate = c.ContractDate, 
                    ApartmentNumber = c.Apartment.ApartmentNumber,
                    BuildingName = c.Apartment.Building.BuildingName
                })
                .SingleOrDefaultAsync();
        }

        public async Task<List<RentalContractItemResponse>> SearchRentalContractsAsync(SearchRentalInstallmentsRequest request)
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
                enRentalContractStatus.Terminated => query.Where(c => c.ActualTerminationDate != null),
                enRentalContractStatus.Expired => query.Where(c => c.ReturnDate != null),
                enRentalContractStatus.Upcoming => query.Where(c => c.ReturnDate == null & today < c.ReturnDate),
                enRentalContractStatus.Active => query.Where(c => c.ReturnDate == null & today >= c.ReturnDate),
                _ => query
            };

            return await query.Select(c => new RentalContractItemResponse
            {
                PersonId = c.PersonId,
                PersonName = c.Person.FullName,
                BuildingName = c.Apartment.Building.BuildingName,
                BuildingId = c.Apartment.Building.BuildingId,
                ApartmentNumber = c.Apartment.ApartmentNumber,
                RentalContractId = c.RentalContractId,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                SecurityDepositAgreed = c.SecurityDepositAgreed,
                RentAmount = c.RentAmount,
                MonthlyInstallmentsCount = c.RentalInstallments.Count(),
                TotalPaidAmount = c.ReceiptAllocations.Sum(r => r.Amount),

                RentalContractStatus = c.ActualTerminationDate != null ? enRentalContractStatus.Terminated :
                c.ReturnDate != null ? enRentalContractStatus.Expired :
                c.ReturnDate == null & today < c.ReturnDate ? enRentalContractStatus.Upcoming : enRentalContractStatus.Active
            })
            .OrderBy(c => c.StartDate)
            .ThenBy(c => c.BuildingName)
            .ThenBy(c => c.PersonName)
            .ToListAsync();
        }
    }
}
