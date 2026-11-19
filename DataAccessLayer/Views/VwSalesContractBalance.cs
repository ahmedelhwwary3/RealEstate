using System;
using System.Collections.Generic;

namespace DataAccessLayer.Views;

public partial class VwSalesContractBalance
{
    public long SalesContractId { get; set; }

    public DateOnly ContractDate { get; set; }

    public long ApartmentId { get; set; }

    public long BuildingId { get; set; }

    public long PersonId { get; set; }

    public byte PaymentType { get; set; }

    public decimal ContractPrice { get; set; }

    public decimal DownPayment { get; set; }

    public decimal DownPaymentPaid { get; set; }

    public decimal InstallmentsTotal { get; set; }

    public decimal InstallmentsPaid { get; set; }

    public decimal? TotalPaid { get; set; }

    public decimal? RemainingAmount { get; set; }

    public bool? IsCompleted { get; set; }

    public bool? HasOverdue { get; set; }
}
