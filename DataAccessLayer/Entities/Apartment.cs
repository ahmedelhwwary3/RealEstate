using DataAccessLayer.Repositories.Apartments.Enum;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Apartment
{
    public long ApartmentId { get; set; }

    public long BuildingId { get; set; }

    public byte FloorNumber { get; set; }

    public string ApartmentNumber { get; set; } = null!;

    public decimal Area { get; set; }

    public byte RoomsCount { get; set; }

    public byte BathroomsCount { get; set; }

    public enFinishingType  FinishingType { get; set; }

    public enApartmentConstructionStatus ConstructionStatus { get; set; }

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

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>(); 

    public virtual ICollection<ReceiptAllocation> ReceiptAllocations { get; set; } = new List<ReceiptAllocation>();

    public virtual ICollection<MaterialIssue> MaterialIssues { get; set; } = new List<MaterialIssue>();

    public virtual User? ModifiedByNavigation { get; set; }

    public virtual ICollection<RentalContract> RentalContracts { get; set; } = new List<RentalContract>();

    public virtual SalesContract? SalesContract { get; set; }
}
