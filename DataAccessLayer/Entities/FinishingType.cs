using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class FinishingType
{
    public int FinishingTypeId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Apartment> Apartments { get; set; } = new List<Apartment>();
}
