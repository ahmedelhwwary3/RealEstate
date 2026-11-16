using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class BackupHistory
{
    public long BackupHistoryId { get; set; }

    public byte BackupType { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; } 

    public byte HostStatus { get; set; }

    public byte ClientStatus { get; set; }

    public long? BackupSizeBytes { get; set; }

    public string? ErrorMessage { get; set; }
}
