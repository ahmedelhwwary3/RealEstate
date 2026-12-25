using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.DTOs
{
    public class UpdateItemRequest
    {
        public long ItemId { get; set; }
        public enItemCategory Category { get; set; }
        public enItemUnit Unit { get; set; }
        public bool IsActive { get; set; }
        public string ItemName { get; set; } 
        public string Notes { get; set; }
        public long UserId { get; set; }
    }
}
