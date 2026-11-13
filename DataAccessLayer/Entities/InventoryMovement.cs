using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class InventoryMovement
{
    public long InventoryMovementId { get; set; }

    public long ItemId { get; set; }

    public byte MovementType { get; set; }

    public byte ReferenceType { get; set; }

    public long ReferenceId { get; set; }

    public string ReferenceNumber { get; set; } = null!;

    public DateOnly MovementDate { get; set; }

    public decimal QuantityIn { get; set; }

    public decimal QuantityOut { get; set; }

    public decimal UnitCost { get; set; }

    public decimal TotalCost { get; set; }

    public decimal QuantityAfter { get; set; }

    public decimal AverageCostAfter { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Item Item { get; set; } = null!;
}
