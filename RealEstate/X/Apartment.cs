using System;
using System.Collections.Generic;

namespace RealEstate.X;

public partial class Apartment
{
    public long ApartmentId { get; set; }

    public long BuildingId { get; set; }

    public byte FloorNumber { get; set; }

    public string ApartmentNumber { get; set; } = null!;

    public decimal Area { get; set; }

    public byte RoomsCount { get; set; }

    public byte BathroomsCount { get; set; }

    public byte FinishingType { get; set; }

    public byte ConstructionStatus { get; set; }

    public decimal? SuggestedSalePrice { get; set; }

    public decimal? SuggestedRentPrice { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Building Building { get; set; } = null!;
}
