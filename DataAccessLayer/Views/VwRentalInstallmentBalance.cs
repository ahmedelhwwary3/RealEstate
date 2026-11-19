using System;
using System.Collections.Generic;

namespace DataAccessLayer.Views;

public partial class VwRentalInstallmentBalance
{
    public long RentalInstallmentId { get; set; }

    public long RentalContractId { get; set; }

    public long ApartmentId { get; set; }

    public long PersonId { get; set; }

    public int InstallmentNumber { get; set; }

    public DateOnly PeriodStartDate { get; set; }

    public DateOnly PeriodEndDate { get; set; }

    public DateOnly DueDate { get; set; }

    public decimal Amount { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal? RemainingAmount { get; set; }

    public bool? IsOverdue { get; set; }
}
