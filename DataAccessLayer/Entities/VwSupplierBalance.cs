using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VwSupplierBalance
{
    public long SupplierId { get; set; }

    public string SupplierName { get; set; } = null!;

    public decimal TotalPurchases { get; set; }

    public decimal TotalReturns { get; set; }

    public decimal TotalPayments { get; set; }

    public decimal? OutstandingBalance { get; set; }
}
