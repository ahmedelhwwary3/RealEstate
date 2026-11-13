using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class PurchaseInvoice
{
    public long PurchaseInvoiceId { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public string? SupplierInvoiceNumber { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public long SupplierId { get; set; }

    public string SupplierNameSnapshot { get; set; } = null!;

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal AdditionalCosts { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();

    public virtual ICollection<PurchaseReturn> PurchaseReturns { get; set; } = new List<PurchaseReturn>();

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<SupplierPaymentAllocation> SupplierPaymentAllocations { get; set; } = new List<SupplierPaymentAllocation>();
}
