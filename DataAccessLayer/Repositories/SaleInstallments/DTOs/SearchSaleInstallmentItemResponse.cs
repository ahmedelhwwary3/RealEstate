using DataAccessLayer.Repositories.RentalContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SaleInstallments.DTOs
{
    public class SearchSaleInstallmentItemResponse
    {  
        public long SalesContractId { get; set; }
        public long SaleInstallmentId { get; set; }
        public long ApartmentId { get; set; }
        public long BuildingId { get; set; }
        public long PersonId { get; set; }

        public int InstallmentNumber { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal DueAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }

        public enInstallmentPaymentStatus PaymentStatus { get; set; }
        public string ApartmentNumber { get; set; }
        public string BuildingName { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
    }
}
