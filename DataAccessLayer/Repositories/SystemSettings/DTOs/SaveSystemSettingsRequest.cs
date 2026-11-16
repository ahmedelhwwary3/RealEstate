using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SystemSettings.DTOs
{
    public class SaveSystemSettingsRequest
    {
        public short? AdminAutoLockMinutes { get; set; } = null;

        public short? EmployeeAutoLockMinutes { get; set; } = null; 

        public TimeOnly BackupTime { get; set; }
    }
}
