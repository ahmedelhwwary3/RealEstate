using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class CashTransaction
{
    public long CashTransactionId { get; set; }

    public DateOnly TransactionDate { get; set; }

    public byte Direction { get; set; }

    public byte SourceType { get; set; }

    public long SourceDocumentId { get; set; }

    public string SourceDocumentNumber { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; }
}
