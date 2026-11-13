using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class PurchaseReturn
{
    public long PurchaseReturnId { get; set; }

    public string ReturnNumber { get; set; } = null!;

    public long PurchaseInvoiceId { get; set; }

    public long SupplierId { get; set; }

    public DateOnly ReturnDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual PurchaseInvoice PurchaseInvoice { get; set; } = null!;

    public virtual ICollection<PurchaseReturnItem> PurchaseReturnItems { get; set; } = new List<PurchaseReturnItem>();
}
