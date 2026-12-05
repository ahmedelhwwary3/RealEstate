using DataAccessLayer.Repositories.Buildings.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Buildings.DTOs
{
    public class GetBuildingDetailsResponse
    {
        public string Address { get; set; } 
          
        public string? Notes { get; set; }

        public decimal TotalExpenses { get; set; }

        public enBuildingConstructionStatus ConstructionStatus { get; set; }

        public DateOnly  ConstructionDate { get; set; }

        public string BuildingName { get; set; }

        public bool IsActive { get; set; }

        public int MaterialIssuesCount { get; set; }

        public byte FloorsCount { get; set; }

        public List<BuildingApartementItemResponse> Apartments { get; set; } = new List<BuildingApartementItemResponse>();

    }
}
