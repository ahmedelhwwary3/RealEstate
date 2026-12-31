using Azure.Core;
using DataAccessLayer;
using DataAccessLayer.DTOs;
using DataAccessLayer.Repositories.SupplierPayments.Enums;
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
            var query = Context.SupplierPaymentAllocations.Where(a =>
                       string.IsNullOrEmpty(searchText) ||
                       a.SupplierPayment.Person.FullName.Contains(searchText) ||
                       a.SupplierPayment.Person.Phone.Contains(searchText) ||
                       a.SupplierPayment.Person.NationalId.Contains(searchText) ||
                       a.SupplierPayment.PersonId.ToString().Contains(searchText) ||
                       a.PurchaseInvoice.SupplierInvoiceNumber.Contains(searchText));

            return query.Select(a => new GetPeriodResponse
            {
                MinDate = query.Min(a => a.SupplierPayment.PaymentDate),
                MaxDate = query.Max(a => a.SupplierPayment.PaymentDate),
            }).FirstOrDefault();
        }

        public List<SupplierPaymentAllocationItemResponse> SearchPayments(SearchSupplierInvoiceRequest request)
        {
            var query = Context.SupplierPaymentAllocations
                .Where(a => (string.IsNullOrEmpty(request.SearchText) ||
                       a.SupplierPayment.Person.FullName.Contains(request.SearchText) ||
                       a.SupplierPayment.Person.Phone.Contains(request.SearchText) ||
                       a.SupplierPayment.Person.NationalId.Contains(request.SearchText) ||
                       a.SupplierPayment.PersonId.ToString().Contains(request.SearchText) ||
                       a.PurchaseInvoice.SupplierInvoiceNumber.Contains(request.SearchText))
                       &&
                       (request.MinDate == null || a.SupplierPayment.PaymentDate >= request.MinDate)
                       &&
                       (request.MaxDate == null || a.SupplierPayment.PaymentDate <= request.MaxDate));

            query = request.PaymentStatus switch
            {
                enSupplierPaymentStatus.Unpaid => query.Where(a => a.PurchaseInvoice.SupplierPaymentAllocations.Sum(i => i.Amount) == 0),

                enSupplierPaymentStatus.ParitalPaid => query.Where(a => a.PurchaseInvoice.SupplierPaymentAllocations.Sum(i => i.Amount) > 0 &&
                a.PurchaseInvoice.SupplierPaymentAllocations.Sum(i => i.Amount) < a.PurchaseInvoice.PurchaseInvoiceItems.Sum(i => i.LineTotal)),

                enSupplierPaymentStatus.FullPaid => query.Where(a => a.PurchaseInvoice.SupplierPaymentAllocations.Sum(i => i.Amount) ==
                a.PurchaseInvoice.PurchaseInvoiceItems.Sum(i => i.LineTotal)),

                _ => query
            };

            return query.Select(a => new SupplierPaymentAllocationItemResponse
            {
                SupplierPaymentAllocationId = a.SupplierPaymentAllocationId,
                PurchaseInvoiceId = a.PurchaseInvoiceId,

                PaymentDate = a.SupplierPayment.PaymentDate,
                PersonId = a.SupplierPayment.PersonId,
                FullName = a.SupplierPayment.Person.FullName,
                SupplierInvoiceNumber = a.PurchaseInvoice.SupplierInvoiceNumber,
                SupplierPaymentId = a.SupplierPaymentId,
                PaidAmount = a.Amount,
                RemainingAmount = (a.PurchaseInvoice.PurchaseInvoiceItems.Sum(i => i.LineTotal) + a.PurchaseInvoice.AdditionalCosts - a.PurchaseInvoice.DiscountAmount) - a.Amount,
                TotalDueAmount = a.PurchaseInvoice.PurchaseInvoiceItems.Sum(i => i.LineTotal)+a.PurchaseInvoice.AdditionalCosts-a.PurchaseInvoice.DiscountAmount
            }).ToList();
        }
    }
}
