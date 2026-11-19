using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RentalContract
{
    public long RentalContractId { get; set; }

    public DateOnly ContractDate { get; set; }

    public long ApartmentId { get; set; }

    public long PersonId { get; set; }

    public DateOnly StartDate { get; set; }

    public int DurationMonths { get; set; }

    public DateOnly? EndDate { get; set; }

    public decimal RentAmount { get; set; }

    public int PaymentIntervalMonths { get; set; }

    public DateOnly FirstDueDate { get; set; }

    public decimal SecurityDepositAgreed { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public string? DeliveryNotes { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public string? ReturnNotes { get; set; }

    public DateOnly? ActualTerminationDate { get; set; }

    public decimal? DepositRefundedAmount { get; set; }

    public DateOnly? DepositSettlementDate { get; set; }

    public string? DepositSettlementNotes { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Apartment Apartment { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? ModifiedByNavigation { get; set; }

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<ReceiptAllocation> ReceiptAllocations { get; set; } = new List<ReceiptAllocation>();

    public virtual ICollection<RentalInstallment> RentalInstallments { get; set; } = new List<RentalInstallment>();
}
