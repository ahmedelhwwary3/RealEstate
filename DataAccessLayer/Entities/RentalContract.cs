using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RentalContract
{
    public long RentalContractId { get; set; }

    public string ContractNumber { get; set; } = null!;

    public DateOnly ContractDate { get; set; }

    public long ApartmentId { get; set; }

    public long PersonId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public byte DurationUnit { get; set; }

    public int DurationValue { get; set; }

    public decimal RentAmount { get; set; }

    public int PaymentInterval { get; set; }

    public DateOnly FirstDueDate { get; set; }

    public decimal SecurityDepositAgreed { get; set; }

    public DateOnly? ExpectedHandoverDate { get; set; }

    public string TenantNameSnapshot { get; set; } = null!;

    public string TenantPhoneSnapshot { get; set; } = null!;

    public string ApartmentNumberSnapshot { get; set; } = null!;

    public string BuildingNameSnapshot { get; set; } = null!;

    public decimal ApartmentAreaSnapshot { get; set; }

    public string CompanyNameSnapshot { get; set; } = null!;

    public byte ContractStatus { get; set; }

    public string? CancellationReason { get; set; }

    public DateTime? CancelledAt { get; set; }

    public long? CancelledBy { get; set; }

    public DateOnly? ActualTerminationDate { get; set; }

    public string? TerminationReason { get; set; }

    public long? TerminatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Apartment Apartment { get; set; } = null!;

    public virtual ICollection<ApartmentHandover> ApartmentHandovers { get; set; } = new List<ApartmentHandover>();

    public virtual User? CancelledByNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<CustomerRefund> CustomerRefunds { get; set; } = new List<CustomerRefund>();

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<ReceiptAllocation> ReceiptAllocations { get; set; } = new List<ReceiptAllocation>();

    public virtual RentalDepositSettlement? RentalDepositSettlement { get; set; }

    public virtual ICollection<RentalInstallment> RentalInstallments { get; set; } = new List<RentalInstallment>();

    public virtual RentalRentIncrease? RentalRentIncrease { get; set; }

    public virtual User? TerminatedByNavigation { get; set; }
}
