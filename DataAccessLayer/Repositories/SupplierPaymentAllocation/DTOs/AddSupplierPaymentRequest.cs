using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs
{
    public class AddSupplierPaymentRequest
    { 
        public long UserId { get; set; }
        public long PurchaseInvoiceId { get; set; }
        public long PersonId { get; set; }
        public decimal Amount { get; set; }
        public DateOnly PaymentDate { get; set; }
        public string Notes { get; set; }
    }
}
