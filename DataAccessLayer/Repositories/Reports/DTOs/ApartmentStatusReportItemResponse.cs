using DataAccessLayer.Repositories.Apartments.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Reports.DTOs
{
    public class ApartmentStatusReportItemResponse
    {
        public long ApartmentId { get; set; }
        public long BuildingId { get; set; }

        public string BuildingName { get; set; }

        public int FloorNumber { get; set; }
        public string ApartmentNumber { get; set; }

        public enBlockStatus BlockStatus { get; set; }
        public enApartmentConstructionStatus ConstructionStatus { get; set; }

        public bool IsActive { get; set; }

        public decimal Area { get; set; }
        public int RoomsCount { get; set; }
        public int BathroomsCount { get; set; }

        public enFinishingType FinishingType { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
