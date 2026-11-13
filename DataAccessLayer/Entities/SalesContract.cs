using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class SalesContract
{
    public long SalesContractId { get; set; }

    public string ContractNumber { get; set; } = null!;

    public DateOnly ContractDate { get; set; }

    public long ApartmentId { get; set; }

    public long PersonId { get; set; }

    public byte PaymentType { get; set; }

    public decimal ContractPrice { get; set; }

    public decimal DownPayment { get; set; }

    public int? InstallmentCount { get; set; }

    public int? InstallmentInterval { get; set; }

    public DateOnly? FirstDueDate { get; set; }

    public DateOnly? ExpectedHandoverDate { get; set; }

    public string BuyerNameSnapshot { get; set; } = null!;

    public string BuyerPhoneSnapshot { get; set; } = null!;

    public string ApartmentNumberSnapshot { get; set; } = null!;

    public string BuildingNameSnapshot { get; set; } = null!;

    public decimal ApartmentAreaSnapshot { get; set; }

    public string CompanyNameSnapshot { get; set; } = null!;

    public byte ContractStatus { get; set; }

    public string? CancellationReason { get; set; }

    public DateTime? CancelledAt { get; set; }

    public long? CancelledBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Apartment Apartment { get; set; } = null!;

    public virtual User? CancelledByNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<CustomerRefund> CustomerRefunds { get; set; } = new List<CustomerRefund>();

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<ReceiptAllocation> ReceiptAllocations { get; set; } = new List<ReceiptAllocation>();

    public virtual ICollection<SaleAdditionalPayment> SaleAdditionalPayments { get; set; } = new List<SaleAdditionalPayment>();

    public virtual ICollection<SaleInstallment> SaleInstallments { get; set; } = new List<SaleInstallment>();
}
