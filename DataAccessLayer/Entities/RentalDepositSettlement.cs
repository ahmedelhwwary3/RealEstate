using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RentalDepositSettlement
{
    public long RentalDepositSettlementId { get; set; }

    public long RentalContractId { get; set; }

    public decimal RetainedAmount { get; set; }

    public decimal RefundAmount { get; set; }

    public string? DamageDescription { get; set; }

    public decimal? EstimatedDamageCost { get; set; }

    public DateOnly SettlementDate { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<CustomerRefund> CustomerRefunds { get; set; } = new List<CustomerRefund>();

    public virtual RentalContract RentalContract { get; set; } = null!;
}
