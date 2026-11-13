using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class PurchaseReturnItem
{
    public long PurchaseReturnItemId { get; set; }

    public long PurchaseReturnId { get; set; }

    public long PurchaseInvoiceId { get; set; }

    public long PurchaseInvoiceItemId { get; set; }

    public long ItemId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal LineTotal { get; set; }

    public virtual Item Item { get; set; } = null!;

    public virtual PurchaseInvoiceItem PurchaseInvoiceItem { get; set; } = null!;

    public virtual PurchaseReturn PurchaseReturn { get; set; } = null!;
}
