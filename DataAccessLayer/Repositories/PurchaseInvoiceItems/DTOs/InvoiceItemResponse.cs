using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs
{
    public class InvoiceItemResponse
    {
        public string ItemName { get; set; }
        public long ItemId { get; set; }
        public decimal UnitCost { get; set; }
        public decimal Quantity { get; set; }
        public enItemUnit ItemUnit { get; set; }
        public enItemCategory ItemCategory { get; set; }
    }
}
