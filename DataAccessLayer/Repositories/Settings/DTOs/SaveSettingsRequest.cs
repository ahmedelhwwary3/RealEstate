using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Setting.DTOs
{
    public sealed class SaveSettingsRequest
    {
        public short? AdminAutoLockMinutes { get; set; } = null;

        public short? EmployeeAutoLockMinutes { get; set; } = null; 

        public TimeOnly BackupTime { get; set; }
        public string CompanyName { get; set; } = null!;

        public string? Address { get; set; } = null;

        public string? MainPhone { get; set; } = null;

        public string? SecondaryPhone { get; set; } = null;

        public string? LogoPath { get; set; } = null;
        public long? ModifiedBy { get; set; }
    }
}
