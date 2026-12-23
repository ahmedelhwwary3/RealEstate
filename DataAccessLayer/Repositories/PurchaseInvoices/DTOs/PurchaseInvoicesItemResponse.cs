using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.PurchaseInvoices.DTOs
{
    public class PurchaseInvoicesItemResponse
    {
        public long PurchaseInvoiceId { get; set; }

        public DateOnly InvoiceDate { get; set; }

        public long PersonId { get; set; }

        public string  SupplierInvoiceNumber { get; set; }

        public decimal DiscountAmount { get; set; }
        public decimal AdditionalCosts { get; set; }
        public int ItemsCount { get; set; }  
        public decimal TotalPaid { get; set; }
        public decimal DueAmount { get; set; }
        public decimal RemainingAmount => DueAmount - TotalPaid;
    }
}
