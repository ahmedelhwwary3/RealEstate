using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.PurchaseInvoices.DTOs
{
    public class AddPurchaseInvoiceItemRequest
    {
        public long ItemId { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Quantity { get; set; }
    }
}
