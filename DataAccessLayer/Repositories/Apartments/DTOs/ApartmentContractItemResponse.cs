using DataAccessLayer.Repositories.SalesContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Apartments.DTOs
{
    public class ApartmentContractItemResponse
    { 
        public DateOnly ContractDate { get; set; }
        public decimal ContractAmount { get; set; }
        public string? Notes { get; set; }
        public long ContractId { get; set; }
        public enContractType ContractType { get; set; }
    }
}
