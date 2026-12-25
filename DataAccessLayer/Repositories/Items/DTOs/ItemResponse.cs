using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.DTOs
{
    public class ItemResponse
    { 
        public enItemCategory Item_Category { get; set; }
        public bool IsActive { get; set; }
        public string ItemName { get; set; }
        public enItemUnit Item_Unit { get; set; }
        public decimal MinimumStock { get; set; }
        public long ItemId { get; set; }

        public decimal MaterialIssuedItemsQuantity{ get; set; } 
        public decimal InventoryStockQuantity { get; set; }
        public decimal PurchaseUnitCostAvg { get; set; }
        public decimal PurchaseUnitCostMax { get; set; }
        public decimal PurchaseUnitCostMin { get; set; }
    }
}
