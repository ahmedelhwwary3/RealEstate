using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SalesContracts.DTOs;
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
            (request.MaxDate == null || c.ContractDate <= request.MaxDate)
             &&
            (request.PaymentType == null || c.PaymentType == request.PaymentType)
            );

            return await query
                .Select(c => new SaleContractItemResponse
                {
                    ApartmentNumber = c.Apartment.ApartmentNumber,
                    ApartmentId = c.ApartmentId,
                    BuildingId = c.Apartment.BuildingId,
                    BuildingName = c.Apartment.Building.BuildingName,
                    ContractPrice = c.ContractPrice,
                    NationalId = c.Person.NationalId,
                    SalePaymentType = c.PaymentType,
                    PersonId = c.PersonId,
                    PersonName = c.Person.FullName,
                    ContractDate = c.ContractDate,
                    SaleContractId = c.SalesContractId,
                    PaidAmount = c.ReceiptAllocations.Select(r => r.Amount).Sum()
                })
            .OrderBy(c => c.ContractDate)
            .ThenBy(c => c.BuildingName)
            .ThenBy(c => c.PersonName)
            .ToListAsync();
        }

        public async Task<GetSaleContractsPeriodResponse?> GetPeriodAsync(GetSaleContractsPeriondRequest request)
        {
            var query =   Context.SalesContracts
                .AsNoTracking()
                .Where(c =>
            (request.BuildingId == null || c.Apartment.BuildingId == request.BuildingId)
            &&
            (string.IsNullOrEmpty(request.SearchText) || c.Person.FullName.Contains(request.SearchText) ||
            string.IsNullOrEmpty(request.SearchText) || c.Person.NationalId.Contains(request.SearchText))
            );
                
            return await query.Select(c => new GetSaleContractsPeriodResponse
            {
                MinDate = query.Min(c => c.ContractDate),
                MaxDate = query.Max(c => c.ContractDate)
            }).FirstOrDefaultAsync();
        }

        public async Task<SalesContract?> GetWithRecieptAndInstallmentsAsync(long Id)
        {
            return await Context.SalesContracts
                .Include(c => c.ReceiptAllocations)
                .Include(c => c.SaleInstallments)
                .ThenInclude(i => i.ReceiptAllocations)
                .SingleOrDefaultAsync(c => c.SalesContractId == Id);
        }
    }
}
