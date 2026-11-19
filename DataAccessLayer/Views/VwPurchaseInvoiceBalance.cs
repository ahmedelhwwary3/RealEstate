using System;
using System.Collections.Generic;

namespace DataAccessLayer.Views;

public partial class VwPurchaseInvoiceBalance
{
    public long PurchaseInvoiceId { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public long PersonId { get; set; }

    public string? SupplierInvoiceNumber { get; set; }

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal AdditionalCosts { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal? RemainingAmount { get; set; }
}
