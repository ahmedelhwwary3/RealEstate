using System;
using System.Collections.Generic;

namespace DataAccessLayer.Views;

public partial class VwRentalContractStatus
{
    public long RentalContractId { get; set; }

    public long ApartmentId { get; set; }

    public long BuildingId { get; set; }

    public long PersonId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public DateOnly? ActualTerminationDate { get; set; }

    public byte? ContractStatus { get; set; }

    public decimal RentAmount { get; set; }

    public decimal SecurityDepositAgreed { get; set; }

    public decimal DepositCollected { get; set; }

    public decimal DepositRefunded { get; set; }

    public decimal? DepositDeducted { get; set; }

    public decimal RentTotal { get; set; }

    public decimal RentPaid { get; set; }

    public decimal? RentRemaining { get; set; }

    public bool? HasOverdue { get; set; }
}
