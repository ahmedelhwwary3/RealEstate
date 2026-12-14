using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.ReceiptAllocations.Enums;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.SalesContracts
{
    public class SalesContractRepository : Repository<SalesContract>, ISalesContractRepository
    {
        public SalesContractRepository(RealEstateDbContext context) : base(context)
        {
        }

        public async Task<List<SaleContractItemResponse>> SearchSalesContractsInPeriodAsync(SearchSalesContractsRequest request)
        {
            var query = Context.SalesContracts
                .AsNoTracking()
                .Where(c =>
            (request.BuildingId == null || c.Apartment.BuildingId == request.BuildingId)
            &&
            (string.IsNullOrEmpty(request.SearchText) || c.Person.FullName.Contains(request.SearchText) ||
            string.IsNullOrEmpty(request.SearchText) || c.Person.NationalId.Contains(request.SearchText))
            &&
            (request.MinDate == null || c.ContractDate >= request.MinDate)
            &&
            (request.MaxDate == null || c.ContractDate <= request.MaxDate));

            query = request.PaymentType switch
            {
                enSalePaymentType.Cash => query.Where(c => c.InstallmentCount == null),
                enSalePaymentType.Installments => query.Where(c => c.InstallmentCount != null),
                _ => query
            };

            return await query
                .Select(c => new SaleContractItemResponse
                {
                    ApartmentNumber = c.Apartment.ApartmentNumber,
                    ApartmentId = c.ApartmentId,
                    BuildingId = c.Apartment.BuildingId,
                    BuildingName = c.Apartment.Building.BuildingName,
                    ContractPrice = c.ContractPrice,
                    NationalId = c.Person.NationalId,
                    SalePaymentType = c.InstallmentCount==null?
                    enSalePaymentType.Cash:enSalePaymentType.Installments,
                    PersonId = c.PersonId,
                    PersonName = c.Person.FullName,
                    ContractDate = c.ContractDate,
                    SaleContractId = c.SalesContractId,
                    PaidAmount = c.ReceiptAllocations.Select(r => r.Amount).Sum(),
                    DownPayment= c.DownPayment
                })
            .OrderBy(c => c.ContractDate)
            .ThenBy(c => c.BuildingName)
            .ThenBy(c => c.PersonName)
            .ToListAsync();
        }

        public async Task<GetPeriodResponse?> GetPeriodAsync(GetSaleContractsPeriondRequest request)
        {
            var query =   Context.SalesContracts
                .AsNoTracking()
                .Where(c =>
            (request.BuildingId == null || c.Apartment.BuildingId == request.BuildingId)
            &&
            (string.IsNullOrEmpty(request.SearchText) || 
            c.Person.FullName.Contains(request.SearchText) ||
            c.Person.NationalId.Contains(request.SearchText))
            );
                
            return await query.Select(c => new GetPeriodResponse
            {
                MinDate = query.Min(c => c.ContractDate),
                MaxDate = query.Max(c => c.ContractDate)
            }).FirstOrDefaultAsync();
        }

        public async Task<SalesContract?> GetWithRecieptAndInstallmentsAsync(long Id)
        {
            return await Context.SalesContracts 
                .Include(c => c.SaleInstallments)
                .ThenInclude(i => i.ReceiptAllocations)
                .ThenInclude(a=>a.Receipt)
                .SingleOrDefaultAsync(c => c.SalesContractId == Id);
        }

        public async Task<GetContractByIdResponse?> GetContractByIdAsync(long Id)
        {
            return await Context.SalesContracts
                .Where(c => c.SalesContractId == Id)
                .Select(c => new GetContractByIdResponse
                {
                    ApartmentId = c.ApartmentId,
                    BuildingId = c.Apartment.BuildingId,
                    ContractPrice=c.ContractPrice,
                    AreaAtContract = c.AreaAtContract,
                    ContractDate = c.ContractDate,
                    DownPayment = c.DownPayment, 
                    Notes = c.Notes,
                    FirstDueDate = c.FirstDueDate,
                    ExpectedHandoverDate = c.ExpectedHandoverDate,
                    InstallmentCount = c.InstallmentCount
                }).SingleOrDefaultAsync();
        }

        public async Task<GetSaleContractWithInstallmentsResponse?> GetContractWithInstallmentsAsync(long saleContractId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow); 

            return await Context.SalesContracts
                .Where(c => c.SalesContractId == saleContractId)
                .Select(c => new GetSaleContractWithInstallmentsResponse
                {
                    Installments = c.SaleInstallments.Select(i => new SaleContractInstallmentItemResponse
                    {
                        InstallmentNumber = i.InstallmentNumber,
                        DueDate = i.DueDate,
                        DueAmount = i.Amount,

                        PaidAmount = i.ReceiptAllocations.Sum(r => r.Amount),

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

                    }).ToList(),

                    ApartmentNumber = c.Apartment.ApartmentNumber,
                    BuildingName = c.Apartment.Building.BuildingName,
                    ApartmentId = c.ApartmentId,
                    BuildingId = c.Apartment.BuildingId,
                    DueAmount = c.ContractPrice,
                    ContractDate = c.ContractDate,
                    CustomerName = c.Person.FullName,
                    TotalPaid = c.ReceiptAllocations.Select(r => r.Amount).Sum(),
                    SaleInstallmentPaymentType = c.InstallmentCount != null ? enSalePaymentType.Installments : enSalePaymentType.Cash
                }).SingleOrDefaultAsync();
        }

        public async Task<long?> GetUnpaidCashContractIdByApartmentIdAsync(long apartmentId)
        {
            return await Context.SalesContracts
                .Where(c => c.ApartmentId == apartmentId &&
                c.ReceiptAllocations.Where(a=>a.AllocationType==enReceiptAllocationType.SaleCashPayment)
                .Select(a=>a.Amount).Sum()<c.ContractPrice)
                .Select(c=>c.SalesContractId)
                .SingleOrDefaultAsync();
        }

        public async Task<long?> GetUnpaidDownPaymentContractIdByApartmentIdAsync(long apartmentId)
        {
            return await Context.SalesContracts
               .Where(c => c.ApartmentId == apartmentId &&
               c.ReceiptAllocations.Where(a=>a.AllocationType==enReceiptAllocationType.SaleDownPayment)
               .Select(a => a.Amount).Sum() < c.DownPayment)
               .Select(c => c.SalesContractId)
               .SingleOrDefaultAsync();
        }
    }
}
