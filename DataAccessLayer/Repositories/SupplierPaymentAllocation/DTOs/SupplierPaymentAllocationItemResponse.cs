using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs
{
    public class SupplierPaymentAllocationItemResponse
    {
        public long SupplierPaymentId { get; set; }
        public long SupplierPaymentAllocationId { get; set; }
        public long PurchaseInvoiceId { get; set; }

        public decimal PaidAmount { get; set; }
        public decimal TotalDueAmount { get; set; }
        public decimal RemainingAmount { get; set; }

        public DateOnly PaymentDate { get; set; }

        public string SupplierInvoiceNumber { get; set; }

        public long PersonId { get; set; }
        public string FullName { get; set; }

    }
}
