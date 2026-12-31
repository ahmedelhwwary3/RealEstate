using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.DTOs
{
    public class ItemUnitDetails
    {
        public decimal CostMin { get; set; }
        public decimal CostMax { get; set; }
        public decimal CostAVG { get; set; }
        public enItemUnit Type { get; set; }
    }
}
