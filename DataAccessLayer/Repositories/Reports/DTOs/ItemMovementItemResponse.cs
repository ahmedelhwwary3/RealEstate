using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Reports.DTOs
{

    public class ItemMovementItemResponse
    {
        public enMovementType MovementType { get; set; } 

        public DateTime TransactionDate { get; set; }

        public long ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;

        public enItemCategory Category { get; set; }
        public enItemUnit Unit { get; set; }  

        public long? BuildingId { get; set; }
        public string? BuildingName { get; set; }

        public long? ApartmentId { get; set; }
        public string? ApartmentNumber { get; set; }

        public decimal Quantity { get; set; }
        public decimal TotalCost { get; set; }
    }

}
