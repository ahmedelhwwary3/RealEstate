using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.SalesContracts.DTOs
{
    public class UpdateSaleContractRequest
    {
        public long UserId { get; set; }
        public long SaleContractId { get; set; }
        public DateOnly FirstDueDate { get; set; } 
        public string? Notes { get; set; }
        public int InstallmentIntervalMonths { get; set; }
    }
}
