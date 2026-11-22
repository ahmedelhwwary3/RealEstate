using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Setting.DTOs
{
    public sealed class GetSettingsResponse
    { 

        public short? AdminAutoLockMinutes { get; set; }

        public short? EmployeeAutoLockMinutes { get; set; } 

        public TimeOnly BackupTime { get; set; } 
        public string CompanyName { get; set; } = null!;

        public string? Address { get; set; } = null;

        public string? MainPhone { get; set; } = null;

        public string? SecondaryPhone { get; set; } = null;

        public string? LogoPath { get; set; } = null; 
    }
}
