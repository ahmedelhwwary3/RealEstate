using System;
using System.Collections.Generic;

namespace DataAccessLayer.Views;

public partial class VwBuildingProfitability
{
    public long BuildingId { get; set; }

    public string BuildingName { get; set; } = null!;

    public decimal? SalesCollected { get; set; }

    public decimal RentCollected { get; set; }

    public decimal MaterialsCost { get; set; }

    public decimal ExpensesTotal { get; set; }

    public decimal? Profit { get; set; }
}
