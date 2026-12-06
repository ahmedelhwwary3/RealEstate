using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Sales.DTOs
{
    public sealed class OverdueInstallmentItemDto
    {
        public long SaleInstallmentId { get; set; }
        public long SalesContractId { get; set; }

        public string BuildingName { get; set; } = string.Empty;
        public string ApartmentNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; } 
        public int InstallmentNumber { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal RemainingAmount { get; set; }

        public int DaysOverdue { get; set; } 
         
    }
}
