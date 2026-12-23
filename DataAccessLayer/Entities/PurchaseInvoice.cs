using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class PurchaseInvoice
{
    public long PurchaseInvoiceId { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public long PersonId { get; set; }

    public string SupplierInvoiceNumber { get; set; } = null!;

    public decimal DiscountAmount { get; set; }

    public decimal AdditionalCosts { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!; 

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();

    public virtual ICollection<SupplierPaymentAllocation> SupplierPaymentAllocations { get; set; } = new List<SupplierPaymentAllocation>();
}
