using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.PurchaseInvoices.DTOs
{
    public class AddPurchaseInvoiceRequest
    {
        public List<AddPurchaseInvoiceItemRequest> Items { get; set; }
        public decimal AddtionalCosts { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime InvoiceDate { get; set; }
    }
}
