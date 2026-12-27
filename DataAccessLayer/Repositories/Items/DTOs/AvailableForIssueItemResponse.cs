using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.DTOs
{
    public class AvailableForIssueItemResponse:AvailableForPurchaseItemResponse
    { 
        public decimal UnitCost { get; set; }
        public decimal Quantity { get; set; }
        public long PurchaseItemId { get; set; }
    }
}
