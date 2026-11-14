using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class ActivityLog
{
    public long ActivityLogId { get; set; }

    public long UserId { get; set; }

    public enActivityLogActionType ActionType { get; set; }

    public string? EntityType { get; set; }

    public long? EntityId { get; set; }

    public string Description { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
