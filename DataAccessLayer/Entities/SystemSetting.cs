using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class SystemSetting
{
    public int SystemSettingsId { get; set; }

    public short? AdminAutoLockMinutes { get; set; }

    public short? EmployeeAutoLockMinutes { get; set; } 

    public TimeOnly BackupTime { get; set; } 

    public DateTime ModifiedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;
}
