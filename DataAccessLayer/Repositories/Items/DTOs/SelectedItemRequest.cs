using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.DTOs
{
    public class SelectedItemRequest
    {
        public string ItemName { get; set; }
        public long ItemId { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? UnitCostAverage { get; set; }
        public decimal Quantity { get; set; }
    }
}
