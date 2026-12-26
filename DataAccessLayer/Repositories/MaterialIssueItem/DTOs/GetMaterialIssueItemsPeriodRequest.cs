using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.MaterialIssueItem.DTOs
{
    public class GetMaterialIssueItemsPeriodRequest
    {
        public long? BuildingId { get; set; }
        public long? ApartmentId { get; set; }
        public string SearchText { get; set; }
    }
}
