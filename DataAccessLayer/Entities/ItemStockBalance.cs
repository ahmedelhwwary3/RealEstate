using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class ItemStockBalance
{
    public long ItemId { get; set; }

    public decimal QuantityOnHand { get; set; }

    public decimal AverageUnitCost { get; set; }

    public DateTime LastUpdatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Item Item { get; set; } = null!;
}
