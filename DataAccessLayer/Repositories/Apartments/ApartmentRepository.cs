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
        public async Task<List<LookupDTO>> GetUnpaidContractApartmentsLookUpItemsAsync(long buildingId)
        {
            return await Context.Apartments
                .AsNoTracking()
                .Where(a =>
                    a.BuildingId == buildingId
                    &&
                    (
                        // Rental Contracts
                        a.RentalContracts.Any(c =>
                            c.ReceiptAllocations
                                .Where(r => r.AllocationType == enReceiptAllocationType.RentalInstallment)
                                .Sum(r =>  r.Amount) < c.RentAmount * c.DurationMonths

                            ||

                            c.ReceiptAllocations
                                .Where(r => r.AllocationType == enReceiptAllocationType.RentalDeposit)
                                .Sum(r => (decimal?)r.Amount) < c.SecurityDepositAgreed
                        )

                        ||

                        // Sales Contract
                        (
                            a.SalesContract != null
                            &&
                            (
                                a.SalesContract.ReceiptAllocations
                                    .Where(r => r.AllocationType == enReceiptAllocationType.SaleCashPayment)
                                    .Sum(r => (decimal?)r.Amount) < a.SalesContract.ContractPrice

                                ||

                                a.SalesContract.ReceiptAllocations
                                    .Where(r => r.AllocationType == enReceiptAllocationType.SaleDownPayment)
                                    .Sum(r => (decimal?)r.Amount) < a.SalesContract.DownPayment

                                ||

                                a.SalesContract.ReceiptAllocations
                                    .Where(r => r.AllocationType == enReceiptAllocationType.SaleInstallment)
                                    .Sum(r => (decimal?)r.Amount) <
                                    (a.SalesContract.ContractPrice - a.SalesContract.DownPayment)
                            )
                        )
                    )
                )
                .OrderBy(a => a.Building.BuildingName)
                .Select(a => new LookupDTO
                {
                    Id = a.ApartmentId,
                    Name = $"الدور {a.FloorNumber} - الشقة {a.ApartmentNumber}"
                })
                .ToListAsync();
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
                    a.RentalContracts.Any(r => r.ReturnDate != null)
                        ? enIsBlockStatus.BlockedForRent

                    : a.SalesContract != null
                        ? enIsBlockStatus.BlockedForSale

                    : !a.IsActive
                        ? enIsBlockStatus.Inactive

                    : enIsBlockStatus.Available
                )
                .FirstOrDefaultAsync( );
        }



        public async Task<GetAllocationTypeResponse?> GetAllocationTypeAsync(long apartmentId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            return await Context.Apartments
                .Where(a => a.ApartmentId == apartmentId)
                .Select(a =>

                    // Sale Down Payment
                    a.SalesContract != null &&
                    a.SalesContract.DownPayment >
                    a.SalesContract.ReceiptAllocations
                        .Where(r => r.AllocationType == enReceiptAllocationType.SaleDownPayment)
                        .Sum(r => r.Amount)

                    ? new GetAllocationTypeResponse
                    {
                        AllocationType = enReceiptAllocationType.SaleDownPayment,
                        RemainingAmount = a.SalesContract.DownPayment -
                            (a.SalesContract.ReceiptAllocations
                                .Where(r => r.AllocationType == enReceiptAllocationType.SaleDownPayment)
                                .Sum(r => r.Amount))
                    }

                    :

                    // Sale Installment
                    a.SalesContract != null &&
                    a.SalesContract.SaleInstallments.Any(i =>
                        i.DueDate <= today &&
                        i.Amount > i.ReceiptAllocations.Sum(r => r.Amount))

                    ? new GetAllocationTypeResponse
                    {
                        AllocationType = enReceiptAllocationType.SaleInstallment,
                        RemainingAmount = a.SalesContract.SaleInstallments
                            .Where(i => i.DueDate <= today &&
                                i.Amount > i.ReceiptAllocations.Sum(r => r.Amount))
                            .OrderBy(i => i.DueDate)// the old overdue one (if more than 1 are overdue)
                            .Select(i => i.Amount -
                                (i.ReceiptAllocations.Sum(r => r.Amount)))
                            .FirstOrDefault()
                    }

                    :

                    // Rental Installment
                    a.RentalContracts.Any(c =>
                        c.RentalInstallments.Any(i =>
                            i.DueDate <= today &&
                            i.Amount > i.ReceiptAllocations.Sum(r => r.Amount)))

                    ? new GetAllocationTypeResponse
                    {
                        AllocationType = enReceiptAllocationType.RentalInstallment,
                        RemainingAmount = a.RentalContracts
                            .SelectMany(c => c.RentalInstallments)
                            .Where(i => i.DueDate <= today &&
                                i.Amount > i.ReceiptAllocations.Sum(r => r.Amount))
                            .OrderBy(i => i.DueDate)
                            .Select(i => i.Amount -
                                (i.ReceiptAllocations.Sum(r => r.Amount)))
                            .FirstOrDefault()
                    }

                    :

                    // Rental Deposit
                    a.RentalContracts.Any(c =>
                        c.SecurityDepositAgreed > 0 &&
                        !c.RentalInstallments.Any(i =>
                            i.Amount > i.ReceiptAllocations.Sum(r => r.Amount)) &&
                        c.SecurityDepositAgreed >
                            (c.ReceiptAllocations
                                .Where(r => r.AllocationType == enReceiptAllocationType.RentalDeposit)
                                .Sum(r => r.Amount)))

                    ? new GetAllocationTypeResponse
                    {
                        AllocationType = enReceiptAllocationType.RentalDeposit,
                        RemainingAmount = a.RentalContracts
                            .Where(c => c.SecurityDepositAgreed > 0 &&
                                !c.RentalInstallments.Any(i =>
                                    i.Amount > i.ReceiptAllocations.Sum(r => r.Amount)))
                            .Select(c => c.SecurityDepositAgreed -
                                (c.ReceiptAllocations
                                    .Where(r => r.AllocationType == enReceiptAllocationType.RentalDeposit)
                                    .Sum(r => r.Amount)))
                            .FirstOrDefault()
                    }

                    :

                    // Default
                    new GetAllocationTypeResponse
                    {
                        AllocationType = enReceiptAllocationType.SaleCashPayment,
                        RemainingAmount = a.SalesContract.ContractPrice
                    } 
                )
                .FirstOrDefaultAsync();
        }


    }
}
