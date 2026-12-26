using DataAccessLayer.Repositories.Items.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.PurchaseInvoices.DTOs
{
    public class AddPurchaseInvoiceRequest
    {
        public List<AddSelectedItemRequest> InvoiceItems { get; set; }

        public long UserId { get; set; }
        public long PersonId { get; set; }
        public string? Notes { get; set; }
        public decimal AddtionalCosts { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateOnly InvoiceDate { get; set; }
    }
}
