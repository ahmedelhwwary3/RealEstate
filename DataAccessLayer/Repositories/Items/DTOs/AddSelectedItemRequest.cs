using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.DTOs
{
    public class AddSelectedItemRequest
    {
        public long? PurchaseItemId { get; set; }
        public long ItemId { get; set; }
        public decimal  UnitCost { get; set; } 
        public decimal Quantity { get; set; }
    }
}
