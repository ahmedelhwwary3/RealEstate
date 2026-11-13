using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class SaleInstallment
{
    public long SaleInstallmentId { get; set; }

    public long SalesContractId { get; set; }

    public int InstallmentNumber { get; set; }

    public DateOnly DueDate { get; set; }

    public decimal OriginalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ReceiptAllocation> ReceiptAllocations { get; set; } = new List<ReceiptAllocation>();

    public virtual SalesContract SalesContract { get; set; } = null!;
}
