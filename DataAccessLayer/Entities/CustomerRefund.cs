using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class CustomerRefund
{
    public long CustomerRefundId { get; set; }

    public string RefundNumber { get; set; } = null!;

    public byte RefundType { get; set; }

    public long? SalesContractId { get; set; }

    public long? RentalContractId { get; set; }

    public long? RentalDepositSettlementId { get; set; }

    public long PersonId { get; set; }

    public string PersonNameSnapshot { get; set; } = null!;

    public DateOnly RefundDate { get; set; }

    public decimal Amount { get; set; }

    public string? Reason { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Person Person { get; set; } = null!;

    public virtual RentalContract? RentalContract { get; set; }

    public virtual RentalDepositSettlement? RentalDepositSettlement { get; set; }

    public virtual SalesContract? SalesContract { get; set; }
}
