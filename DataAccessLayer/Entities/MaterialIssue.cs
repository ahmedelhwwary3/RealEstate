using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class MaterialIssue
{
    public long MaterialIssueId { get; set; }

    public string IssueNumber { get; set; } = null!;

    public long BuildingId { get; set; }

    public DateOnly IssueDate { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual Building Building { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<MaterialIssueItem> MaterialIssueItems { get; set; } = new List<MaterialIssueItem>();
}
