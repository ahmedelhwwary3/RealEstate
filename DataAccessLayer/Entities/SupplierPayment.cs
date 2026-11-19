using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class SupplierPayment
{
    public long SupplierPaymentId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public long PersonId { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? ModifiedByNavigation { get; set; }

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<SupplierPaymentAllocation> SupplierPaymentAllocations { get; set; } = new List<SupplierPaymentAllocation>();
}
