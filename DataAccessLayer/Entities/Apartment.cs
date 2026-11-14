using RepositoryLayer.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Apartment
{
    public long ApartmentId { get; set; }

    public long BuildingId { get; set; }

    public long FloorId { get; set; }

    public string ApartmentNumber { get; set; } = null!;

    public decimal Area { get; set; }

    public byte RoomsCount { get; set; }

    public byte BathroomsCount { get; set; }

    public int? FinishingTypeId { get; set; }

    public byte ConstructionStatus { get; set; }

    public decimal? SuggestedSalePrice { get; set; }

    public decimal? SuggestedRentPrice { get; set; }

    public string? Notes { get; set; }

    public bool IsBlockedForSale { get; set; }

    public bool IsBlockedForRent { get; set; }

    public string? BlockReason { get; set; }

    public enRecordStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<ApartmentHandover> ApartmentHandovers { get; set; } = new List<ApartmentHandover>();

    public virtual Building Building { get; set; } = null!;

    public virtual FinishingType? FinishingType { get; set; }

    public virtual Floor Floor { get; set; } = null!;

    public virtual ICollection<RentalContract> RentalContracts { get; set; } = new List<RentalContract>();

    public virtual SalesContract? SalesContract { get; set; }
}
