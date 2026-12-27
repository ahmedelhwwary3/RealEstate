using System;
using System.Collections.Generic;

namespace RealEstate.X;

public partial class Building
{
    public long BuildingId { get; set; }

    public string BuildingName { get; set; } = null!;

    public string? Address { get; set; }

    public byte ConstructionStatus { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public DateOnly ConstructionDate { get; set; }

    public byte FloorsCount { get; set; }

    public virtual ICollection<Apartment> Apartments { get; set; } = new List<Apartment>();
}
