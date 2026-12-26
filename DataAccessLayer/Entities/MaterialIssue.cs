using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class MaterialIssue
{
    public long MaterialIssueId { get; set; }

    public DateOnly IssueDate { get; set; }

    public long  BuildingId { get; set; }

    public long? ApartmentId { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Apartment? Apartment { get; set; }

    public virtual Building  Building { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<MaterialIssueItem> MaterialIssueItems { get; set; } = new List<MaterialIssueItem>();

    public virtual User? ModifiedByNavigation { get; set; }
}
