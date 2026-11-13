using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Item
{
    public long ItemId { get; set; }

    public string ItemName { get; set; } = null!;

    public int ItemCategoryId { get; set; }

    public int UnitId { get; set; }

    public string? Description { get; set; }

    public string? Barcode { get; set; }

    public decimal MinimumStock { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();

    public virtual ItemCategory ItemCategory { get; set; } = null!;

    public virtual ItemStockBalance? ItemStockBalance { get; set; }

    public virtual ICollection<MaterialIssueItem> MaterialIssueItems { get; set; } = new List<MaterialIssueItem>();

    public virtual User? ModifiedByNavigation { get; set; }

    public virtual ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();

    public virtual ICollection<PurchaseReturnItem> PurchaseReturnItems { get; set; } = new List<PurchaseReturnItem>();

    public virtual UnitOfMeasure Unit { get; set; } = null!;
}
