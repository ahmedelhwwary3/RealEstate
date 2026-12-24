using DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.PurchaseInvoices.DTOs
{
    public class GetInvoiceDetailsResponse
    {
       public List<InvoiceItemResponse> Items { get; set; }
         
        public DateOnly InvoiceDate { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalDueAmount { get; set; }
        public decimal AdditionalCosts { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalTotalDueAmount { get; set; }
        public string Notes { get; set; }

    }
}
