using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Purchases.DTOs
{
    public class InventoryOverviewDto
    {
        public int TotalItemsCount { get; set; }

        public decimal AvailableStock { get; set; }
    }
}
