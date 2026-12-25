using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs
{
    public class PurchasedItemResponse
    {
        public long PurchaseInvoiceItemId { get; set; }
        public long PurchaseInvoiceId { get; set; }

        public long ItemId { get; set; }
        public string ItemName { get; set; }

        public enItemCategory Category { get; set; }

        public enItemUnit Unit { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitCost { get; set; }

        public decimal LineTotal { get; set; }

        public DateOnly PurchaseDate { get; set; }

        public string InvoiceNumber { get; set; }

        public string SupplierName { get; set; }

        public long SupplierId { get; set; }

        public bool IsActive { get; set; }
    }
}
