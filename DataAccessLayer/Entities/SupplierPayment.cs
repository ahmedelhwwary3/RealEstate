using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class SupplierPayment
{
    public long SupplierPaymentId { get; set; }

    public string PaymentNumber { get; set; } = null!;

    public long SupplierId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<SupplierPaymentAllocation> SupplierPaymentAllocations { get; set; } = new List<SupplierPaymentAllocation>();
}
