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
                    SecurityDepositAgreed = c.SecurityDepositAgreed, 
                    StartDate = c.StartDate,
                    RentAmount = c.RentAmount,
                    EndDate = c.EndDate , 
                    BuildingId=c.Apartment.BuildingId
                })
                .SingleOrDefaultAsync();
        }

        public async Task<GetRentalContractActionDataResponse?> GetContractActionDataByIdAsync(long Id)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            return await Context.RentalContracts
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
                enRentalContractStatus.DepositSettled => query.Where(c => c.DepositSettlementDate != null),
                enRentalContractStatus.Returned => query.Where(c => c.ReturnDate != null && c.DepositSettlementDate == null),
                enRentalContractStatus.Terminated => query.Where(c => c.ActualTerminationDate != null && c.DepositSettlementDate == null && c.ReturnDate == null),
                enRentalContractStatus.Active => query.Where(c => c.DeliveryDate != null && c.DepositSettlementDate == null && c.ReturnDate == null && c.ActualTerminationDate == null),
                enRentalContractStatus.Upcoming => query.Where(c => c.DeliveryDate != null && c.DepositSettlementDate == null && c.ReturnDate == null && c.ActualTerminationDate == null),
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
            .ToListAsync();
        }

        public async Task<RentalContract?> GetWithRecieptAndInstallmentsAsync(long rentalContractId)
        {
            return await Context.RentalContracts
                .Where(c => c.RentalContractId == rentalContractId)
                .Include(c => c.RentalInstallments)
                .Include(c => c.ReceiptAllocations)
                .ThenInclude(c => c.Receipt)
                .SingleOrDefaultAsync();
        }

        public async Task<enRentalContractStatus?> GetContractStatusAsync(long rentalContractId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            return await Context.RentalContracts
                .Where(c => c.RentalContractId == rentalContractId)
                .Select(c => c.DepositSettlementDate != null ? enRentalContractStatus.DepositSettled :
                c.ReturnDate != null ? enRentalContractStatus.Returned :
                c.EndDate <= today ? enRentalContractStatus.Expired :
                c.ActualTerminationDate != null ? enRentalContractStatus.Terminated :
                c.DeliveryDate != null ? enRentalContractStatus.Active :
                enRentalContractStatus.Upcoming)
                .SingleOrDefaultAsync();
        }
    }
}
