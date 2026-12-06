using DataAccessLayer.Repositories.SaleInstallments.DTOs;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SalesContracts.DTOs
{
    public class GetSaleContractWithInstallmentsResponse
    {
        public List<SaleContractInstallmentItemResponse> Installments { get; set; } = new List<SaleContractInstallmentItemResponse>();
         
        public string ApartmentNumber { get; set; }
        public string BuildingName { get; set; }
        public long ApartmentId { get; set; }
        public long BuildingId { get; set; }
        public decimal DueAmount { get; set; }
        public DateOnly ContractDate { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal RemaingAmount => DueAmount- TotalPaid;
        public enSalePaymentType SaleInstallmentPaymentType { get; set; }
    }
}
