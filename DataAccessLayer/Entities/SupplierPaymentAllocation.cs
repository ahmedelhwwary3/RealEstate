using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class SupplierPaymentAllocation
{
    public long SupplierPaymentAllocationId { get; set; }

    public long SupplierPaymentId { get; set; }

    public long PurchaseInvoiceId { get; set; }

    public long SupplierId { get; set; }

    public decimal AllocatedAmount { get; set; }

    public virtual PurchaseInvoice PurchaseInvoice { get; set; } = null!;

    public virtual SupplierPayment SupplierPayment { get; set; } = null!;
}
