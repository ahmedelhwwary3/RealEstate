using DataAccessLayer.Repositories.Reports.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Reports.DTOs
{
    public class GetReportPeriodRequest
    {
        public long? BuildingId { get; set; }
        public enReportTypeFilter ReportType { get; set; }
    }
}
