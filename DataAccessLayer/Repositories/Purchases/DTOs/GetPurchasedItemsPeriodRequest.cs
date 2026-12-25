using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Purchases.DTOs
{
    public class GetPurchasedItemsPeriodRequest
    {
        public enItemCategory? Category { get; set; }
        public string SearchText { get; set; }
    }
}
