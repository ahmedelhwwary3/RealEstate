using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class SalesContract
{
    public long SalesContractId { get; set; }

    public DateOnly ContractDate { get; set; }

    public long ApartmentId { get; set; }

    public long PersonId { get; set; }

    public enSalePaymentType PaymentType { get; set; }

    public decimal ContractPrice { get; set; }

    public decimal DownPayment { get; set; }

    public int? InstallmentCount { get; set; }

    public int? InstallmentIntervalMonths { get; set; }

    public DateOnly? FirstDueDate { get; set; }

    public DateOnly? ExpectedHandoverDate { get; set; }

    public decimal AreaAtContract { get; set; }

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

    public virtual ICollection<SaleInstallment> SaleInstallments { get; set; } = new List<SaleInstallment>();
}
