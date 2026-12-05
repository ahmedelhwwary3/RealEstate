using DataAccessLayer.Repositories.Apartments.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Apartments.DTOs
{
    public class UpdateApartmentRequest
    {
        public string ApartmentNumber { get; set; }
        public long ApartmentId { get; set; }
        public decimal Area { get; set; }
        public bool IsActive { get; set; } 
        public enApartmentConstructionStatus ConstructionStatus { get; set; }
        public enFinishingType FinishingType { get; set; }

        public byte BathroomCounts { get; set; }
        public byte RoomsCount { get; set; }
        public long UserId { get; set; }
        public byte FloorNumber { get; set; }
        public string Notes { get; set; }
    }
}
