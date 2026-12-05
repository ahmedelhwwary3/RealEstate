using DataAccessLayer.Repositories.SalesContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Reports.DTOs
{
    public class SalesContractBalancesReportItemResponse
    {
        public long SalesContractId { get; set; }

        public DateTime ContractDate { get; set; }

        public long ApartmentId { get; set; }
        public long BuildingId { get; set; }

        public string BuildingName { get; set; }
        public string ApartmentNumber { get; set; }

        public long PersonId { get; set; }

        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }

        public enSalePaymentType PaymentType { get; set; }

        public decimal ContractPrice { get; set; }
        public decimal DownPayment { get; set; }

        public decimal DownPaymentPaid { get; set; }

        public decimal InstallmentsTotal { get; set; }
        public decimal InstallmentsPaid { get; set; }

        public decimal TotalPaid { get; set; }
        public decimal RemainingAmount { get; set; }

        public bool IsCompleted { get; set; } 
    }
}
