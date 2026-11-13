using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class FinancialReversal
{
    public long FinancialReversalId { get; set; }

    public byte OriginalDocumentType { get; set; }

    public long OriginalDocumentId { get; set; }

    public string OriginalDocumentNumber { get; set; } = null!;

    public string ReversalNumber { get; set; } = null!;

    public DateOnly ReversalDate { get; set; }

    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; }

    public long CreatedBy { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;
}
