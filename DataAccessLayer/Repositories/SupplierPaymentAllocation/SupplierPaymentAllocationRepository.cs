using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs;

namespace RepositoryLayer.Repositories.SupplierPaymentAllocations
{
    public class SupplierPaymentAllocationRepository : Repository<SupplierPaymentAllocation>, ISupplierPaymentAllocationRepository
    {
        public SupplierPaymentAllocationRepository(RealEstateDbContext context) : base(context)
        {
        }

        public GetPeriodResponse? GetPeriod(string searchText)
        {
            var query = Context.SupplierPaymentAllocations.Where(a => string.IsNullOrEmpty(searchText) ||
                       a.SupplierPayment.Person.FullName.Contains(searchText) ||
                       a.SupplierPayment.Person.Phone.Contains(searchText) ||
                       a.SupplierPayment.Person.NationalId.Contains(searchText) ||
                       a.SupplierPayment.PersonId.ToString().Contains(searchText));

            return query.Select(a => new GetPeriodResponse
            {
                MinDate = query.Min(a => a.SupplierPayment.PaymentDate),
                MaxDate = query.Max(a => a.SupplierPayment.PaymentDate),
            }).FirstOrDefault();
        }

        public List<SupplierPaymentAllocationItemResponse> SearchPayments(SearchSupplierInvoiceRequest request)
        {
            return Context.SupplierPaymentAllocations
                .Where(a => (string.IsNullOrEmpty(request.SearchText) ||
                       a.SupplierPayment.Person.FullName.Contains(request.SearchText) ||
                       a.SupplierPayment.Person.Phone.Contains(request.SearchText) ||
                       a.SupplierPayment.Person.NationalId.Contains(request.SearchText) ||
                       a.SupplierPayment.PersonId.ToString().Contains(request.SearchText))
                       &&
                       (request.MinDate==null||a.SupplierPayment.PaymentDate>=request.MinDate)
                       &&
                       (request.MaxDate == null || a.SupplierPayment.PaymentDate <= request.MaxDate))

                .Select(a => new SupplierPaymentAllocationItemResponse
                {
                    SupplierPaymentAllocationId = a.SupplierPaymentAllocationId,
                    PurchaseInvoiceId = a.PurchaseInvoiceId,
                    Amount = a.Amount,

                    PaymentDate = a.SupplierPayment.PaymentDate,
                    PersonId = a.SupplierPayment.PersonId,
                    FullName=a.SupplierPayment.Person.FullName,
                    SupplierInvoiceNumber= a.PurchaseInvoice.SupplierInvoiceNumber,

                    TotalDueAmount = a.PurchaseInvoice.PurchaseInvoiceItems.Sum(i => i.LineTotal)
                }).ToList();
        }
    }
}
