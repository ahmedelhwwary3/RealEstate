using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VwInventoryStock
{
    public long ItemId { get; set; }

    public string ItemName { get; set; } = null!;

    public string CategoryName { get; set; } = null!;

    public string UnitName { get; set; } = null!;

    public decimal MinimumStock { get; set; }

    public decimal QuantityOnHand { get; set; }

    public decimal AverageUnitCost { get; set; }

    public decimal? StockValue { get; set; }

    public int StockStatus { get; set; }
}
