using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.DTOs
{
    public class AvailableItemResponse
    { 
        public enItemCategory Category { get; set; }
        public enItemUnit Unit { get; set; }
        public long ItemId { get; set; }
        public string ItemName { get; set; }
    }
}
