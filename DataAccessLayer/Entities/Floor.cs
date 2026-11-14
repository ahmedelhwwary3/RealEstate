using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Floor
{
    public long FloorId { get; set; }

    public long BuildingId { get; set; }

    public int FloorNumber { get; set; }

    public string FloorName { get; set; } = null!;

    public string? Notes { get; set; }

    public enRecordStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<Apartment> Apartments { get; set; } = new List<Apartment>();

    public virtual Building Building { get; set; } = null!;
}
