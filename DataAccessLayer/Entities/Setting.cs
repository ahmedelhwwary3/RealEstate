using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Setting
{
    public int SettingsId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? Address { get; set; }

    public string? MainPhone { get; set; }

    public string? SecondaryPhone { get; set; }

    public string? LogoPath { get; set; }

    public short? AdminAutoLockMinutes { get; set; }

    public short? EmployeeAutoLockMinutes { get; set; }

    public TimeOnly BackupTime { get; set; }

    public DateTime ModifiedAt { get; set; }

    public long? ModifiedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual User? ModifiedByNavigation { get; set; }
}
