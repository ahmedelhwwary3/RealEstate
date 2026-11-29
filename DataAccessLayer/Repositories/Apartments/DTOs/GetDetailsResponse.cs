using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Apartments.DTOs
{
    public class GetDetailsResponse
    {
        public string ApartmentNumber { get; set; }
        public decimal Area { get; set; }
        public bool IsActive { get; set; } 
        public byte RoomsCount { get; set; }
        public byte BathroomsCount { get; set; }
        public enBlockStatus BlockStatus { get; set; }
        public string? BlockReason { get; set; }
        public long BuildingId { get; set; }
        public string BuildingName { get; set; }
        public enApartmentConstructionStatus ConstructionStatus { get; set; }
        public enFinishingType FinishingType { get; set; }


        public List<ApartmentContractItemResponse> Contracts { get; set; } = new List<ApartmentContractItemResponse>();
    }
}
