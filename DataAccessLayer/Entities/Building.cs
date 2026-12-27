using DataAccessLayer.Repositories.Buildings.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Building
{
    public byte FloorsCount { get; set; }
    public long BuildingId { get; set; }

    public string BuildingName { get; set; } = null!;

    public string? Address { get; set; }

    public enBuildingConstructionStatus ConstructionStatus { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public DateOnly ConstructionDate { get; set; }

    public virtual ICollection<Apartment> Apartments { get; set; } = new List<Apartment>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    public virtual ICollection<MaterialIssue> MaterialIssues { get; set; } = new List<MaterialIssue>();

    public virtual User? ModifiedByNavigation { get; set; }
}
