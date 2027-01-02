using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.MaterialIssueItem.DTOs
{
    public class MaterialIssueItemResponse
    { 
        public string BuildingName { get; set; }
        public string? ApartmentNumber { get; set; }
        public long ItemId { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Quantity { get; set; }
        public long MaterialIssueId { get; set; }
        public long? BuildingId { get; set; }
        public long? ApartmentId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string? Notes { get; set; }
        public string ItemName { get; set; }
    }
}
