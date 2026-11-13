using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class UnitOfMeasure
{
    public int UnitId { get; set; }

    public string UnitName { get; set; } = null!;

    public string? UnitSymbol { get; set; }

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
}
