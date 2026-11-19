using System;
using System.Collections.Generic;

namespace DataAccessLayer.Views;

public partial class VwItemStock
{
    public long ItemId { get; set; }

    public string ItemName { get; set; } = null!;

    public byte Category { get; set; }

    public byte Unit { get; set; }

    public decimal MinimumStock { get; set; }

    public bool IsActive { get; set; }

    public decimal QuantityPurchased { get; set; }

    public decimal PurchasedCost { get; set; }

    public decimal QuantityIssued { get; set; }

    public decimal IssuedCost { get; set; }

    public decimal? QuantityOnHand { get; set; }

    public decimal? AverageUnitCost { get; set; }

    public bool? IsBelowMinimum { get; set; }
}
