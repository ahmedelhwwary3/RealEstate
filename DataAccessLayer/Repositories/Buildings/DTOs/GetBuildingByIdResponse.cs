using DataAccessLayer.Repositories.Buildings.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.Buildings.DTOs
{
    public class GetBuildingByIdResponse
    {
        public string BuildingName { get; set; }
        public enBuildingConstructionStatus ConstructionStatus { get; set; }
        public bool IsActive { get; set; }
        public string Address { get; set; }
        public DateOnly ConstructionDate { get; set; }
        public string? Notes { get; set; }
        public  byte FloorsCount { get; set; }
    }
}
