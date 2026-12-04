using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SalesContracts.DTOs
{
    public class GetContractByIdResponse
    {
        public long ApartmentId { get; set; }
        public long BuildingId { get; set; }

        public decimal AreaAtContract { get; set; }
        public DateOnly ContractDate { get; set; }

        public decimal ContractPrice { get; set; }
        public decimal DownPayment { get; set; } 

        public int? InstallmentCount { get; set; }
        public DateOnly? FirstDueDate { get; set; }
        public DateOnly? ExpectedHandoverDate { get; set; }

        public string? Notes { get; set; }
    }
}
