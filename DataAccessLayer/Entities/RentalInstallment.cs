using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RentalInstallment
{
    public long RentalInstallmentId { get; set; }

    public long RentalContractId { get; set; }

    public int InstallmentNumber { get; set; }

    public DateOnly PeriodStartDate { get; set; }

    public DateOnly PeriodEndDate { get; set; }

    public DateOnly DueDate { get; set; }

    public decimal OriginalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ReceiptAllocation> ReceiptAllocations { get; set; } = new List<ReceiptAllocation>();

    public virtual RentalContract RentalContract { get; set; } = null!;
}
