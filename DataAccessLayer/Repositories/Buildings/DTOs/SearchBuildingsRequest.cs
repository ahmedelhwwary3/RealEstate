using DataAccessLayer.Repositories.Buildings.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Buildings.DTOs
{
    public class SearchBuildingsRequest
    {
        public string BuildingName { get; set; } = string.Empty;
        /// <summary>
        /// null means all
        /// </summary>
        public enBuildingConstructionStatus? ConstructionStatus { get; set; } = null;

        /// <summary>
        /// null means all
        /// </summary>
        public bool? IsActive { get; set; } = null;

    }
}
