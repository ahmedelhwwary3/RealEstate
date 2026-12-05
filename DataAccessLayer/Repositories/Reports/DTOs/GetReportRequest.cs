//using DataAccessLayer.Enums.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Reports.DTOs
{
    public class GetReportRequest

    {
        public long? BuildingId { get; set; } 
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; } 
    }
}
