using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Reports.DTOs
{
    public class PurchaseInvoiceBalancesReportItemResponse
    {
        public long PurchaseInvoiceId { get; set; }

        public DateTime InvoiceDate { get; set; }

        public long PersonId { get; set; }

        public string SupplierName { get; set; }
        public string SupplierInvoiceNumber { get; set; }

        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal AdditionalCosts { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
    }
}
