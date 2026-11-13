using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class PurchaseInvoiceItem
{
    public long PurchaseInvoiceItemId { get; set; }

    public long PurchaseInvoiceId { get; set; }

    public long ItemId { get; set; }

    public string ItemNameSnapshot { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal LineTotal { get; set; }

    public virtual Item Item { get; set; } = null!;

    public virtual PurchaseInvoice PurchaseInvoice { get; set; } = null!;

    public virtual ICollection<PurchaseReturnItem> PurchaseReturnItems { get; set; } = new List<PurchaseReturnItem>();
}
