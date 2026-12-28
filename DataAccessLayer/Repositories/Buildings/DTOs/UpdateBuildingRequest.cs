using DataAccessLayer.Repositories.Buildings.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.Buildings.DTOs
{
    public class UpdateBuildingRequest
    {
        public byte FloorsCount { get; set; }
        public long BuildingId { get; set; }
        public string BuildingName { get; set; }
        public enBuildingConstructionStatus ConstructionStatus { get; set; }
        public bool IsActive { get; set; }
        public string Address { get; set; }
        public DateOnly ConstructionDate { get; set; }
        public string? Notes { get; set; } = null;
        public long UserId { get; set; }
    }
}
