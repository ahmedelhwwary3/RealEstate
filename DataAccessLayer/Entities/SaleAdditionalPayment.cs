using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class SaleAdditionalPayment
{
    public long SaleAdditionalPaymentId { get; set; }

    public long SalesContractId { get; set; }

    public long ReceiptId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Receipt Receipt { get; set; } = null!;

    public virtual ICollection<ReceiptAllocation> ReceiptAllocations { get; set; } = new List<ReceiptAllocation>();

    public virtual SalesContract SalesContract { get; set; } = null!;
}
