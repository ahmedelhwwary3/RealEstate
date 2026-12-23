using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.PurchaseInvoices.DTOs;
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
    }
}
