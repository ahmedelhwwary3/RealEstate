using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Apartments.DTOs
{
    public class ApartmentItemResponse
    { 
        public long BuildingId { get; set; }
        public long ApartmentId { get; set; }

        public string BuildingName { get; set; }

        public int FloorNumber { get; set; }

        public string ApartmentNumber { get; set; } = null!;

        public decimal Area { get; set; }

        public byte RoomsCount { get; set; }

        public byte BathroomsCount { get; set; }

        public enFinishingType? ApartmentFinishingType { get; set; }

        public enApartmentConstructionStatus ApartmentConstructionStatus { get; set; } 

        public enBlockStatus ApartmentBlockStatus { get; set; }

        public string? BlockReason { get; set; } 

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }  
    }
}
