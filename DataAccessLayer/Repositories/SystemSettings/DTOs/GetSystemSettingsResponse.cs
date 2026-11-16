using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SystemSettings.DTOs
{
    public class GetSystemSettingsResponse
    { 

        public short? AdminAutoLockMinutes { get; set; }

        public short? EmployeeAutoLockMinutes { get; set; } 

        public TimeOnly BackupTime { get; set; }  
    }
}
