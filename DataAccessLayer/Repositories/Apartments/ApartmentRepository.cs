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

        public bool ExistsInBuilidingByApartmentNumber(string ApartmentNumber, long buildingId)
        {
            var exists = Context.Apartments
                .Where(a => a.ApartmentNumber == ApartmentNumber && a.BuildingId == buildingId)
                .Any();
            return exists;
        }

        public GetApartmentByIdResponse? GetApartmentById(long Id)
        {
            return Context.Apartments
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
                }).SingleOrDefault();
        }

        public List<LookupDTO> GetBuildingApartmentsLookUpItems(long? buildingId=null)
        {
            return Context.Apartments
                .AsNoTracking()
                .Where(a =>buildingId==null || a.BuildingId == buildingId) 
                .OrderBy(a => a.Building.BuildingName)
                .Select(a => new LookupDTO
                {
                    Id = a.ApartmentId,
                    Name = $"الدور {a.FloorNumber} - الشقة {a.ApartmentNumber}"
                })
                .ToList();
        }

        public List<ApartmentItemResponse> SearchApartments(SearchApartmentsRequest request)
        {
            var query = Context.Apartments.Where(a =>
            (request.ApartmentConstructionStatus == null ||
            a.ConstructionStatus == request.ApartmentConstructionStatus)
            &&
            (request.BuildingId == null || a.BuildingId == request.BuildingId)
            &&
            (string.IsNullOrEmpty(request.Search)
            || a.FloorNumber.ToString().Contains(request.Search)
            || a.ApartmentNumber.Contains(request.Search))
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

            return query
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
                                       a.SalesContract != null ? enBlockStatus.Sale : enBlockStatus.Active,
                       BuildingId = a.BuildingId,
                       ApartmentFinishingType = a.FinishingType,
                       ApartmentConstructionStatus = a.ConstructionStatus,
                       FloorNumber = a.FloorNumber,
                       RoomsCount = a.RoomsCount,
                       ApartmentId = a.ApartmentId,
                       BuildingName = a.Building.BuildingName
                   })
                .OrderBy(a => a.CreatedAt)
                .ToList();
        }

        public GetDetailsResponse? GetDetails(long Id)
        {
            var query = Context.Apartments
                .AsNoTracking()
                .Where(a => a.ApartmentId == Id);



            var apartment = query
                .Select(a => new
                {
                    a.ApartmentNumber,
                    a.BathroomsCount,
                    a.Area, 
                    a.RoomsCount,
                    a.BuildingId,
                    BuildingName = a.Building.BuildingName,
                    a.ConstructionStatus,
                    a.FinishingType,
                    BlockStatus = !a.IsActive ? enBlockStatus.Inactive
                                          : a.RentalContracts.Any(r => r.ReturnDate != null) ? enBlockStatus.Rent
                                          : a.SalesContract != null ? enBlockStatus.Sale : enBlockStatus.Active,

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
                .SingleOrDefault();

            if (apartment == null)
                return null;

            return new GetDetailsResponse
            {
                ApartmentNumber = apartment.ApartmentNumber,
                BathroomsCount = apartment.BathroomsCount,
                Area = apartment.Area, 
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
        public List<LookupDTO> GetUnpaidContractApartmentsLookUpItems(
      long buildingId,
      long personId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var apartments = Context.Apartments
                .AsNoTracking()
                .Where(a =>
                    a.BuildingId == buildingId
                    &&

                    (
                        // ===== عقد البيع الخاص بالشخص =====
                        (
                            a.SalesContract != null
                            && a.SalesContract.PersonId == personId

                            &&
                            (
                                // 1) عقد بيع كاش: المبلغ الإجمالي لم يُسدد بالكامل
                                (
                                    a.SalesContract.DownPayment == 0 // cash
                                    && a.SalesContract.ContractPrice >
                                        (a.SalesContract.ReceiptAllocations
                                            .Where(r => r.AllocationType == enReceiptAllocationType.SaleCashPayment)
                                            .Sum(r => (decimal?)r.Amount) ?? 0m)
                                )
                                ||
                                // عقد بيع بالتقسيط
                                (
                                    a.SalesContract.DownPayment > 0

                                    &&
                                    (
                                        // 2) المقدم لم يُسدد بالكامل
                                        a.SalesContract.DownPayment >
                                            (a.SalesContract.ReceiptAllocations
                                                .Where(r => r.AllocationType == enReceiptAllocationType.SaleDownPayment)
                                                .Sum(r => (decimal?)r.Amount) ?? 0m)
                                        ||
                                        // 3) قسط مستحق (تاريخه وصل) ولم يُسدد بالكامل
                                        a.SalesContract.SaleInstallments.Any(i =>
                                            i.DueDate <= today
                                            && i.Amount >
                                                (i.ReceiptAllocations
                                                    .Where(r => r.AllocationType == enReceiptAllocationType.SaleInstallment)
                                                    .Sum(r => (decimal?)r.Amount) ?? 0m))
                                    )
                                )
                            )
                        )
                        ||
                        // ===== عقود الإيجار الخاصة بالشخص =====
                        a.RentalContracts.Any(c =>
                            c.PersonId == personId
                            &&
                            ( 
                                // 4) مبلغ التأمين لم يُسدد بالكامل (الأولوية قبل الأقساط)
                                c.SecurityDepositAgreed >
                                    (c.ReceiptAllocations
                                        .Where(r => r.AllocationType == enReceiptAllocationType.PaidRentalDeposit)
                                        .Sum(r => (decimal?)r.Amount) ?? 0m)
                                ||
                                // 5) قسط إيجار مستحق بالتاريخ ولم يُسدد بالكامل
                                c.RentalInstallments.Any(i =>
                                    i.DueDate <= today
                                    && i.Amount >
                                        (i.ReceiptAllocations
                                            .Where(r => r.AllocationType == enReceiptAllocationType.RentalInstallment)
                                            .Sum(r => (decimal?)r.Amount) ?? 0m))
                                ||

                                c.DepositSettlementDate == null
                            )
                        )
                    ))
                .OrderBy(a => a.FloorNumber)
                .ThenBy(a => a.ApartmentNumber)
                .Select(a => new { a.ApartmentId, a.FloorNumber, a.ApartmentNumber })
                .ToList(); // التنفيذ على قاعدة البيانات هنا

            // بناء النص في الذاكرة
            return apartments
                .Select(a => new LookupDTO
                {
                    Id = a.ApartmentId,
                    Name = $"الدور {a.FloorNumber} - الشقة {a.ApartmentNumber}"
                })
                .ToList();
        } 


        public List<LookupDTO> GetAvailableApartmentsLookUpItems(long buildingId)
        {
            return Context.Apartments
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
               .ToList();
        }

        public enIsBlockStatus? IsBlocked(long id)
        {
            return Context.Apartments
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
                .FirstOrDefault();
        }

        public GetAllocationTypeResponse? GetAllocationType(long apartmentId)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            // ريكويست واحد لقاعدة البيانات: صف واحد فيه المتبقي لكل بند
            var x = Context.Apartments
                .AsNoTracking()
                .Where(a => a.ApartmentId == apartmentId)
                .Select(a => new
                {
                    // 0) كاش: المقدم
                    CashAmount = a.SalesContract.InstallmentCount == null ? (decimal?)a.SalesContract.ContractPrice -
                        (a.SalesContract.ReceiptAllocations
                            .Where(r => r.AllocationType == enReceiptAllocationType.SaleCashPayment)
                            .Sum(r => (decimal?)r.Amount) ?? 0m) : 0,

                    // 1) عقد بيع: المقدم
                    DownPayment = (decimal?)a.SalesContract.DownPayment -
                        (a.SalesContract.ReceiptAllocations
                            .Where(r => r.AllocationType == enReceiptAllocationType.SaleDownPayment)
                            .Sum(r => (decimal?)r.Amount) ?? 0m),

                    // 2) عقد إيجار: التأمين
                    Deposit = a.RentalContracts
                        .Where(c => c.SecurityDepositAgreed > 0)
                        .Select(c => new
                        {
                            c.StartDate,
                            Remaining = c.SecurityDepositAgreed -
                                (c.ReceiptAllocations
                                    .Where(r => r.AllocationType == enReceiptAllocationType.PaidRentalDeposit)
                                    .Sum(r => (decimal?)r.Amount) ?? 0m)
                        })
                        .Where(c => c.Remaining > 0)
                        .OrderBy(c => c.StartDate)
                        .Select(c => (decimal?)c.Remaining)
                        .FirstOrDefault(),

                    // 3) عقد بيع: أقدم قسط مستحق غير مسدد
                    SaleInstallment = a.SalesContract.SaleInstallments
                        .Where(i => i.DueDate <= today)
                        .Select(i => new
                        {
                            i.DueDate,
                            i.InstallmentNumber,
                            Remaining = i.Amount -
                                (i.ReceiptAllocations
                                    .Where(r => r.AllocationType == enReceiptAllocationType.SaleInstallment)
                                    .Sum(r => (decimal?)r.Amount) ?? 0m)
                        })
                        .Where(i => i.Remaining > 0)
                        .OrderBy(i => i.DueDate)
                        .ThenBy(i => i.InstallmentNumber)
                        .Select(i => (decimal?)i.Remaining)
                        .FirstOrDefault(),


                    // 4) عقد إيجار: أقدم قسط مستحق غير مسدد
                    RentalInstallment = a.RentalContracts
                        .SelectMany(c => c.RentalInstallments)
                        .Where(i => i.DueDate <= today)
                        .Select(i => new
                        {
                            i.DueDate,
                            i.InstallmentNumber,
                            Remaining = i.Amount -
                                (i.ReceiptAllocations
                                    .Where(r => r.AllocationType == enReceiptAllocationType.RentalInstallment)
                                    .Sum(r => (decimal?)r.Amount) ?? 0m)
                        })
                        .Where(i => i.Remaining > 0)
                        .OrderBy(i => i.DueDate)
                        .ThenBy(i => i.InstallmentNumber)
                        .Select(i => (decimal?)i.Remaining)
                        .FirstOrDefault(),

                    DepositSettlement = a.RentalContracts
                        .Where(c => c.DepositSettlementDate == null && c.ReturnDate != null && c.ReceiptAllocations
                        .Where(a => a.AllocationType == enReceiptAllocationType.PaidRentalDeposit).Sum(a => a.Amount) > 0)
                        .Select(c => new
                        {
                            c.StartDate,
                            Remaining = c.SecurityDepositAgreed
                        })
                        .OrderBy(c => c.StartDate)
                        .Select(c => (decimal?)c.Remaining)
                        .FirstOrDefault(),
                })
                .FirstOrDefault();

            if (x == null)
                return null;

            // الأولويات بالترتيب (في الذاكرة، من غير أي ريكويست إضافي)
            return x.CashAmount > 0
                ? new GetAllocationTypeResponse
                {
                    AllocationType = enReceiptAllocationType.SaleCashPayment,
                    RemainingAmount = x.CashAmount!.Value
                } : x.DownPayment > 0
                ? new GetAllocationTypeResponse
                {
                    AllocationType = enReceiptAllocationType.SaleDownPayment,
                    RemainingAmount = x.DownPayment!.Value
                }
                : x.SaleInstallment > 0
                ? new GetAllocationTypeResponse
                {
                    AllocationType = enReceiptAllocationType.SaleInstallment,
                    RemainingAmount = x.SaleInstallment!.Value
                }
                : x.Deposit > 0
                ? new GetAllocationTypeResponse
                {
                    AllocationType = enReceiptAllocationType.PaidRentalDeposit,
                    RemainingAmount = x.Deposit!.Value
                }
                : x.RentalInstallment > 0
                ? new GetAllocationTypeResponse
                {
                    AllocationType = enReceiptAllocationType.RentalInstallment,
                    RemainingAmount = x.RentalInstallment!.Value
                }
                : x.DepositSettlement > 0
                ? new GetAllocationTypeResponse
                {
                    AllocationType = enReceiptAllocationType.RentalDepositSettlement,
                    RemainingAmount = x.DepositSettlement!.Value
                } : null;
        }

        public decimal? GetArea(long apartmentId)
        {
            return Context.Apartments
                .Where(a => a.ApartmentId == apartmentId)
                .Select(a => a.Area)
                .SingleOrDefault();
        }
    }
}
