using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.PurchaseInvoiceItems.DTOs
{
    public class SearchPurchasedItemsRequest
    {
        public string SearchText { get; set; }
        public enItemCategory? Category { get; set; }
        public bool? IsActive { get; set; }

        public DateOnly? MinDate { get; set; }
        public DateOnly? MaxDate { get; set; }
    }
}
