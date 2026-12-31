using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
using DataAccessLayer.Repositories.Purchases.DTOs;
using DataAccessLayer.Repositories.SupplierPayments.Enums;
using Microsoft.EntityFrameworkCore;

namespace RepositoryLayer.Repositories.PurchaseInvoices
{
    public class PurchaseInvoiceRepository : Repository<PurchaseInvoice>, IPurchaseInvoiceRepository
    {
        public PurchaseInvoiceRepository(RealEstateDbContext context) : base(context)
        {
        }

        public GetPeriodResponse? GetPeriod(GetPurchaseInvoicesPeriodRequest request)
        {
            var query = Context.PurchaseInvoices
                .AsNoTracking()
                .Where(i => string.IsNullOrEmpty(request.SearchText) || i.Person.FullName.Contains(request.SearchText)
                || i.Person.Phone.Contains(request.SearchText) || i.PersonId.ToString().Contains(request.SearchText));

            query = request.PaymentStatus switch
            {
                enSupplierPaymentStatus.FullPaid => query.Where(i => i.SupplierPaymentAllocations.Sum(a => a.Amount) >=
                i.PurchaseInvoiceItems.Sum(m => m.LineTotal)),
                enSupplierPaymentStatus.ParitalPaid => query.Where(i => i.SupplierPaymentAllocations.Sum(a => a.Amount) <
                i.PurchaseInvoiceItems.Sum(m => m.LineTotal) && i.SupplierPaymentAllocations.Sum(a => a.Amount) > 0),
                enSupplierPaymentStatus.Unpaid => query.Where(i => i.SupplierPaymentAllocations.Sum(a => a.Amount) == 0),
                _ => query
            };

            return query.Select(p => new GetPeriodResponse
            {
                MaxDate = query.Max(i => i.InvoiceDate),
                MinDate = query.Min(i => i.InvoiceDate)
            }).FirstOrDefault();
        }

        public long? GetNextSequence()
        {
            var connection = Context.Database.GetDbConnection();

            using var command = connection.CreateCommand();

            command.CommandText = "SELECT NEXT VALUE FOR dbo.PurchaseInvoiceNumberSequence";

            if (connection.State != System.Data.ConnectionState.Open)
                connection.Open();

            var result = command.ExecuteScalar();

            return result == null || result == DBNull.Value
                ? null
                : Convert.ToInt64(result);
        }

        public List<LookupDTO> GetUnpaidCompletedInvoicesLookUp(long personId)
        {
            return Context.PurchaseInvoices
                .AsNoTracking()
                .Where(p => p.PersonId == personId &&
                p.PurchaseInvoiceItems.Sum(i => i.LineTotal) > p.SupplierPaymentAllocations.Sum(a => a.Amount))
                .Select(p => new LookupDTO
                {
                    Id = p.PurchaseInvoiceId,
                    Name = p.SupplierInvoiceNumber
                }).ToList();
        }

        public decimal? GetRemainingAmount(long purchaseInvoiceId)
        {
            return Context.PurchaseInvoices
               .AsNoTracking()
               .Where(p => p.PurchaseInvoiceId == purchaseInvoiceId && p.PurchaseInvoiceItems.Sum(i => i.LineTotal) > p.SupplierPaymentAllocations.Sum(a => a.Amount))
               .Select(p => p.PurchaseInvoiceItems.Sum(i => i.LineTotal) - p.SupplierPaymentAllocations.Sum(a => a.Amount)+p.AdditionalCosts-p.DiscountAmount)
               .SingleOrDefault();
        }

        public PurchaseInvoice? GetWithPaymentsAndItems(long purchaseInvoiceId)
        {
            return Context.PurchaseInvoices
                .Where(p => p.PurchaseInvoiceId == purchaseInvoiceId)
                .Include(p => p.PurchaseInvoiceItems)
                .Include(p => p.SupplierPaymentAllocations)
                .ThenInclude(a=>a.SupplierPayment)
                .SingleOrDefault();
        }

        public long? GetPersonId(long invoiceId)
        {
            return Context.PurchaseInvoices
                .AsNoTracking()
                .Where(i => i.PurchaseInvoiceId == invoiceId)
                .Select(i => i.PersonId)
                .SingleOrDefault();
        }

        public GetInvoiceDetailsResponse? GetInvoiceDetails(long invoiceId)
        {
            return Context.PurchaseInvoices
                .AsNoTracking()
                .Where(i => i.PurchaseInvoiceId == invoiceId)
                .Select(i => new GetInvoiceDetailsResponse
                {
                    Items = i.PurchaseInvoiceItems.Select(i => new InvoiceItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item.ItemName,
                        Quantity = i.Quantity,
                        UnitCost = i.UnitCost,
                        ItemUnit = i.Item.Unit,
                        ItemCategory = i.Item.Category
                    }).ToList(),

                    Notes=i.Notes,
                    InvoiceDate = i.InvoiceDate,
                    TotalPaid = i.SupplierPaymentAllocations.Sum(a => a.Amount),
                    TotalDueAmount = i.PurchaseInvoiceItems.Sum(m => m.LineTotal),
                    AdditionalCosts = i.AdditionalCosts,
                    DiscountAmount = i.DiscountAmount,
                    FinalTotalDueAmount = i.PurchaseInvoiceItems.Sum(m => m.LineTotal) + i.AdditionalCosts - i.DiscountAmount
                }).SingleOrDefault();
        }
    }
}
