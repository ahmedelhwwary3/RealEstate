using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.SalesContracts.DTOs
{
    public class AddSaleContractRequest
    {
        public long PersonId { get; set; }
        public long UserId { get; set; }

        public long ApartmentId { get; set; } 

        public decimal AreaAtContract { get; set; }
        public DateOnly ContractDate { get; set; }

        public decimal ContractPrice { get; set; }
        public decimal DownPayment { get; set; }

        public int? InstallmentCount { get; set; }
        public DateOnly? FirstDueDate { get; set; } 

        public string? Notes { get; set; }
    }
}
