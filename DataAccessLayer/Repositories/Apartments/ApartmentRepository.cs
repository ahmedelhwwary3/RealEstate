using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.Apartments.DTOs;
using DataAccessLayer.Repositories.Apartments.Enum;
using DataAccessLayer.Repositories.ReceiptAllocations.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.Apartments
{
    public class ApartmentRepository : Repository< Apartment>, IApartmentRepository
    {
        public ApartmentRepository(RealEstateDbContext context) : base(context)
        {
        }

        public bool ExistsByApartmentNumber(string ApartmentNumber, long buildingId)
        {
            var exists = Context.Apartments
                .Where(a => a.ApartmentNumber == ApartmentNumber && a.BuildingId == buildingId)
                .Any();
            return exists;
        }

        public async Task<GetApartmentByIdResponse?> GetApartmentByIdAsync(long Id)
        {
            return await Context.Apartments
                   .AsNoTracking()
                .Where(a => a.ApartmentId == Id)
                .Select(a => new GetApartmentByIdResponse
                {
                    Area = a.Area,
                    IsActive = a.IsActive,
                    BuildingId = a.BuildingId,
                    ConstructionStatus = a.ConstructionStatus,
                    FinishingType = a.FinishingType,
                    ApartmentNumber=a.ApartmentNumber,
                    BathroomCounts=a.BathroomsCount,
                    FloorNumber=a.FloorNumber,
                    Notes=a.Notes,
                    RoomsCount=a.RoomsCount,
                    UserId=a.CreatedBy
                }).SingleOrDefaultAsync();
        }

        public async Task<List<LookupDTO>> GetBuildingApartmentsLookUpItemsAsync(long buildingId)
        {
            return await Context.Apartments
                .AsNoTracking()
                .Where(a => a.BuildingId == buildingId) 
                .OrderBy(a => a.Building.BuildingName)
                .Select(a => new LookupDTO
                {
                    Id = a.ApartmentId,
                    Name = $"الدور {a.FloorNumber} - الشقة {a.ApartmentNumber}"
                })
                .ToListAsync();
        }

        public async Task<List<ApartmentItemResponse>> SearchApartmentsAsync(SearchApartmentsRequest request)
        { 
            var query = Context.Apartments.Where(a =>
            (request.ApartmentConstructionStatus == null ||
            a.ConstructionStatus == request.ApartmentConstructionStatus) 
            &&
            (request.BuildingId == null || a.BuildingId == request.BuildingId) 
            &&
            (string.IsNullOrEmpty(request.Search) 
            || a.FloorNumber.ToString().Contains(request.Search)
            || a.ApartmentNumber.Contains(request.Search) ||
            a.Building.BuildingName.Contains(request.Search))  
            &&
            (request.IsActive == null || a.IsActive == request.IsActive) 
            &&
            (request.FinishingType == null || a.FinishingType == request.FinishingType)
            );

            query = request.BlockStatus switch
            {
                enBlockStatus.Inactive => query.Where(c => !c.IsActive),
                enBlockStatus.Rent => query.Where(c => c.RentalContracts.Any(r => r.ReturnDate != null)),
                enBlockStatus.Sale => query.Where(c => c.SalesContract != null),
                _ => query
            };

            return await query
                   .AsNoTracking()
                   .Select(a => new ApartmentItemResponse
                   {
                       ApartmentNumber = a.ApartmentNumber,
                       Area = a.Area,
                       CreatedAt = a.CreatedAt,
                       BathroomsCount = a.BathroomsCount,
                       IsActive = a.IsActive,
                       ApartmentBlockStatus = a.IsActive == false ? enBlockStatus.Inactive : a.RentalContracts
                                       .Any(r => r.ReturnDate != null) ? enBlockStatus.Rent :
                                       a.SalesContract != null ? enBlockStatus.Sale : enBlockStatus.None,
                       BuildingId = a.BuildingId,
                       ApartmentFinishingType = a.FinishingType,
                       ApartmentConstructionStatus = a.ConstructionStatus,
                       FloorNumber = a.FloorNumber,
                       RoomsCount = a.RoomsCount,
                       ApartmentId = a.ApartmentId,
                       BuildingName = a.Building.BuildingName
                   })
                .OrderBy(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<GetDetailsResponse?> GetDetailsAsync(long Id)
        {
            var query = Context.Apartments
                .AsNoTracking()
                .Where(a => a.ApartmentId == Id);



            var apartment = await query
                .Select(a => new
                {
                    a.ApartmentNumber,
                    a.BathroomsCount,
                    a.Area,
                    a.IsActive,
                    a.RoomsCount,
                    a.BuildingId,
                    BuildingName = a.Building.BuildingName,
                    a.ConstructionStatus,
                    a.FinishingType,
                    BlockStatus = a.IsActive ? enBlockStatus.Inactive
                                          : a.RentalContracts.Any(r => r.ReturnDate != null) ? enBlockStatus.Rent
                                          : a.SalesContract != null ? enBlockStatus.Sale : enBlockStatus.None,

                    RentalContracts = a.RentalContracts
                        .Select(c => new ApartmentContractItemResponse
                        {
                            ContractDate = c.ContractDate,
                            ContractAmount = c.RentAmount,
                            Notes = c.Notes,
                            ContractId = c.RentalContractId,
                            ContractType = enContractType.Rental
                        })
                        .OrderBy(c => c.ContractDate)
                        .ToList(),

                    SalesContract = a.SalesContract == null
                        ? null
                        : new ApartmentContractItemResponse
                        {
                            ContractDate = a.SalesContract.ContractDate,
                            ContractAmount = a.SalesContract.ContractPrice,
                            Notes = a.SalesContract.Notes,
                            ContractId = a.SalesContract.SalesContractId,
                            ContractType = enContractType.Sale
                        }
                })
                .SingleOrDefaultAsync();

            if (apartment == null)
                return null;

            return new GetDetailsResponse
            {
                ApartmentNumber = apartment.ApartmentNumber,
                BathroomsCount = apartment.BathroomsCount,
                Area = apartment.Area,
                IsActive = apartment.IsActive,
                RoomsCount = apartment.RoomsCount,
                BlockStatus = apartment.BlockStatus, 
                BuildingId = apartment.BuildingId,
                BuildingName = apartment.BuildingName,
                ConstructionStatus = apartment.ConstructionStatus,
                FinishingType = apartment.FinishingType,

                Contracts = apartment.RentalContracts
                    .Concat(
                        apartment.SalesContract == null
                            ? Enumerable.Empty<ApartmentContractItemResponse>()
                            : new[] { apartment.SalesContract }
                    )
                    .ToList()
            };


        }
        public async Task<List<LookupDTO>> GetUnpaidContractApartmentsLookUpItemsAsync(
    long buildingId,
    long personId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var apartments = await Context.Apartments
                .AsNoTracking()
                .Where(a =>
                    a.BuildingId == buildingId
                    &&
                    (
                        // ===== Sales contract of this person =====
                        (
                            a.SalesContract != null
                            && a.SalesContract.PersonId == personId
                            &&
                            (
                                // 1) Down payment not fully paid
                                a.SalesContract.DownPayment >
                                    (a.SalesContract.ReceiptAllocations
                                        .Where(r => r.AllocationType == enReceiptAllocationType.SaleDownPayment)
                                        .Sum(r => (decimal?)r.Amount) ?? 0m)

                                ||

                                // 2) A due sale installment not fully paid
                                a.SalesContract.SaleInstallments.Any(i =>
                                    i.DueDate <= today
                                    && i.Amount >
                                        (i.ReceiptAllocations.Sum(r => (decimal?)r.Amount) ?? 0m))
                            )
                        )

                        ||

                        // ===== Rental contracts of this person =====
                        a.RentalContracts.Any(c =>
                            c.PersonId == personId
                            &&
                            (
                                // 3) A due rental installment not fully paid
                                c.RentalInstallments.Any(i =>
                                    i.DueDate <= today
                                    && i.Amount >
                                        (i.ReceiptAllocations.Sum(r => (decimal?)r.Amount) ?? 0m))

                                ||

                                // 4) Security deposit not fully paid
                                (
                                    c.SecurityDepositAgreed > 0
                                    && !c.RentalInstallments.Any(i =>
                                        i.Amount >
                                            (i.ReceiptAllocations.Sum(r => (decimal?)r.Amount) ?? 0m))
                                    && c.SecurityDepositAgreed >
                                        (c.ReceiptAllocations
                                            .Where(r => r.AllocationType == enReceiptAllocationType.RentalDeposit)
                                            .Sum(r => (decimal?)r.Amount) ?? 0m)
                                )
                            )
                        )
                    )
                )
                .OrderBy(a => a.FloorNumber)
                .ThenBy(a => a.ApartmentNumber)
                .Select(a => new { a.ApartmentId, a.FloorNumber, a.ApartmentNumber })
                .ToListAsync();

            // The text is built in memory (not translated to SQL).
            return apartments
                .Select(a => new LookupDTO
                {
                    Id = a.ApartmentId,
                    Name = $"الدور {a.FloorNumber} - الشقة {a.ApartmentNumber}"
                })
                .ToList();
        }


        public async Task<List<LookupDTO>> GetAvailableApartmentsLookUpItemsAsync(long buildingId)
        {
            return await Context.Apartments
               .AsNoTracking()
               .Where(a => 
               (a.BuildingId == buildingId) &&
               (a.RentalContracts.All(r => r.ReturnDate != null)) && // not blocked for rent
               (a.SalesContract==null)// not blocked for sale
               ) 
               .OrderBy(a => a.Building.BuildingName)
               .Select(a => new LookupDTO
               {
                   Id = a.ApartmentId,
                   Name = $"الدور {a.FloorNumber} - الشقة {a.ApartmentNumber}"
               })
               .ToListAsync();
        }

        public async Task<enIsBlockStatus?> IsBlocked(long id)
        {
            return await Context.Apartments
                .Where(a => a.ApartmentId == id)
                .Select(a =>
                    a.SalesContract != null
                        ? enIsBlockStatus.BlockedForSale :

                    a.RentalContracts.Any(r => r.ReturnDate != null)
                        ? enIsBlockStatus.BlockedForRent

                    : !a.IsActive
                        ? enIsBlockStatus.Inactive

                    : enIsBlockStatus.Available
                )
                .FirstOrDefaultAsync();
        }



        public async Task<GetAllocationTypeResponse?> GetAllocationTypeAsync(long apartmentId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            // 1. Sale down payment
            var candidates = Context.SalesContracts
                .Where(c => c.ApartmentId == apartmentId)
                .Select(c => new
                {
                    Priority = 1,
                    SortDate = (DateOnly?)null,
                    InstallmentNumber = (int?)null,
                    AllocationType = enReceiptAllocationType.SaleDownPayment,
                    RemainingAmount = c.DownPayment -
                        (c.ReceiptAllocations
                            .Where(r => r.AllocationType == enReceiptAllocationType.SaleDownPayment)
                            .Sum(r => (decimal?)r.Amount) ?? 0m)
                })

                // 2. Sale installments
                .Concat(Context.SaleInstallments
                    .Where(i => i.SalesContract.ApartmentId == apartmentId
                                && i.DueDate <= today)
                    .Select(i => new
                    {
                        Priority = 2,
                        SortDate = (DateOnly?)i.DueDate,
                        InstallmentNumber = (int?)i.InstallmentNumber,
                        AllocationType = enReceiptAllocationType.SaleInstallment,
                        RemainingAmount = i.Amount -
                            (i.ReceiptAllocations.Sum(r => (decimal?)r.Amount) ?? 0m)
                    }))

                // 3. Rental installments
                .Concat(Context.RentalInstallments
                    .Where(i => i.RentalContract.ApartmentId == apartmentId
                                && i.DueDate <= today)
                    .Select(i => new
                    {
                        Priority = 3,
                        SortDate = (DateOnly?)i.DueDate,
                        InstallmentNumber = (int?)i.InstallmentNumber,
                        AllocationType = enReceiptAllocationType.RentalInstallment,
                        RemainingAmount = i.Amount -
                            (i.ReceiptAllocations.Sum(r => (decimal?)r.Amount) ?? 0m)
                    }))

                // 4. Rental security deposit
                .Concat(Context.RentalContracts
                    .Where(c => c.ApartmentId == apartmentId
                                && c.SecurityDepositAgreed > 0
                                && !c.RentalInstallments.Any(i =>
                                    i.Amount >
                                    (i.ReceiptAllocations.Sum(r => (decimal?)r.Amount) ?? 0m)))
                    .Select(c => new
                    {
                        Priority = 4,
                        SortDate = (DateOnly?)c.StartDate,
                        InstallmentNumber = (int?)null,
                        AllocationType = enReceiptAllocationType.RentalDeposit,
                        RemainingAmount = c.SecurityDepositAgreed -
                            (c.ReceiptAllocations
                                .Where(r => r.AllocationType == enReceiptAllocationType.RentalDeposit)
                                .Sum(r => (decimal?)r.Amount) ?? 0m)
                    }));

            var result = await candidates
                .Where(x => x.RemainingAmount > 0)
                .OrderBy(x => x.Priority)
                .ThenBy(x => x.SortDate)
                .ThenBy(x => x.InstallmentNumber)
                .Select(x => new GetAllocationTypeResponse
                {
                    AllocationType = x.AllocationType,
                    RemainingAmount = x.RemainingAmount
                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
