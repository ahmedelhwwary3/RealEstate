using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Receipt
{
    public long ReceiptId { get; set; }

    public string ReceiptNumber { get; set; } = null!;

    public byte ReceiptType { get; set; }

    public DateOnly ReceiptDate { get; set; }

    public long? PersonId { get; set; }

    public string PersonNameSnapshot { get; set; } = null!;

    public string? PersonPhoneSnapshot { get; set; }

    public decimal Amount { get; set; }

    public byte PaymentMethod { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Person? Person { get; set; }

    public virtual ICollection<ReceiptAllocation> ReceiptAllocations { get; set; } = new List<ReceiptAllocation>();

    public virtual SaleAdditionalPayment? SaleAdditionalPayment { get; set; }
}
