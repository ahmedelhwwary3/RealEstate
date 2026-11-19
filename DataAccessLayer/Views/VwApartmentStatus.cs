using System;
using System.Collections.Generic;

namespace DataAccessLayer.Views;

public partial class VwApartmentStatus
{
    public long ApartmentId { get; set; }

    public long BuildingId { get; set; }

    public int FloorNumber { get; set; }

    public string ApartmentNumber { get; set; } = null!;

    public byte BlockStatus { get; set; }

    public bool IsActive { get; set; }

    public bool? IsSold { get; set; }

    public bool? IsRented { get; set; }

    public byte? Availability { get; set; }
}
