using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class ApartmentHandover
{
    public long ApartmentHandoverId { get; set; }

    public long RentalContractId { get; set; }

    public long ApartmentId { get; set; }

    public byte HandoverType { get; set; }

    public DateOnly HandoverDate { get; set; }

    public byte ConditionStatus { get; set; }

    public string? DamageDescription { get; set; }

    public decimal? EstimatedDamageCost { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual Apartment Apartment { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual RentalContract RentalContract { get; set; } = null!;
}
