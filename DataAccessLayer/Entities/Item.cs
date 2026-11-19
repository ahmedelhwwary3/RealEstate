using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Item
{
    public long ItemId { get; set; }

    public string ItemName { get; set; } = null!;

    public byte Category { get; set; }

    public byte Unit { get; set; }

    public decimal MinimumStock { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<MaterialIssueItem> MaterialIssueItems { get; set; } = new List<MaterialIssueItem>();

    public virtual User? ModifiedByNavigation { get; set; }

    public virtual ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();
}
