using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class MaterialIssueItem
{
    public long MaterialIssueItemId { get; set; }

    public long MaterialIssueId { get; set; }

    public long ItemId { get; set; }

    public decimal Quantity { get; set; }

    public decimal AverageUnitCost { get; set; }

    public decimal TotalCost { get; set; }

    public virtual Item Item { get; set; } = null!;

    public virtual MaterialIssue MaterialIssue { get; set; } = null!;
}
