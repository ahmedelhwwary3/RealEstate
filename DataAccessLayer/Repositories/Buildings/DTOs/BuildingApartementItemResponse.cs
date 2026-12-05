using DataAccessLayer.Repositories.Apartments.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Buildings.DTOs
{
    public class BuildingApartementItemResponse
    {
        public long ApartmentId { get; set; }
        public string ApartmentNumber { get; set; }
        public decimal Area { get; set; }
        public bool IsActive { get; set; }
        public byte RoomsCount { get; set; }
        public byte BathroomsCount { get; set; }
        public enBlockStatus BlockStatus { get; set; }
        public string? BlockReason { get; set; }  
        public enApartmentConstructionStatus ConstructionStatus { get; set; }
        public enFinishingType FinishingType { get; set; }
    }
}
