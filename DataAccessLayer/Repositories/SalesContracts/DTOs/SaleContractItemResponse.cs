using DataAccessLayer.Repositories.SalesContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SalesContracts.DTOs
{
    public class SaleContractItemResponse
    { 
        public decimal? DownPayment { get; set; }
        public long SaleContractId { get; set; }
        public string PersonName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public long PersonId { get; set; }
        public enSalePaymentType SalePaymentType { get; set; }  
        public decimal ContractPrice { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount => ContractPrice - PaidAmount;
        public long ApartmentId { get; set; }
        public string ApartmentNumber { get; set; } = string.Empty;
        public string BuildingName { get; set; } = string.Empty;
        public long BuildingId { get; set; }
        public DateOnly ContractDate { get; set; }
    }
}
