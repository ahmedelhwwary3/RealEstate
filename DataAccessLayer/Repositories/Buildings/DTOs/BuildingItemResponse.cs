using DataAccessLayer.Repositories.Buildings.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.Buildings.DTOs
{
    public class BuildingItemResponse
    {      
        public byte FloorsCount { get; set; }
        public long BuildingId { get; set; }
        public string Address { get; set; }
        public string BuildingName { get; set; }
        public enBuildingConstructionStatus BuildingConstructionStatus { get; set; }
        public bool IsActive { get; set; }
        public int ApartmentsCount { get; set; }
        public int MaterialIssuesCount { get; set; }
        public decimal ExpensesAmount { get; set; }
        public DateOnly ConstructionDate { get; set; }


    }
}
