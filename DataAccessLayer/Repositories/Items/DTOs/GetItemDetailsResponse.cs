using DataAccessLayer.Repositories.Items.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.DTOs
{
    public class GetItemDetailsResponse
    {
        public ItemUnitDetails UnitDetails { get; set; }

        public string ItemName { get; set; }
        public enItemCategory ItemDetailsCategory { get; set; }
        public bool IsActive { get; set; }
        public string Notes { get; set; }

        public decimal IssueQuantities{ get; set; }
        public decimal IssueCosts { get; set; }

        public decimal PurchaseQuantities { get; set; }
        public decimal PurchaseCosts { get; set; }

        public decimal InventoryQuantities =>PurchaseQuantities-IssueQuantities;
        public decimal InventoryCosts => PurchaseCosts-IssueCosts;

    }
}
