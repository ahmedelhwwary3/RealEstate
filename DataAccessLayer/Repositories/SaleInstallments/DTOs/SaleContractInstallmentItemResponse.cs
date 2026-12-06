using DataAccessLayer.Repositories.RentalContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SaleInstallments.DTOs
{
    public class SaleContractInstallmentItemResponse
    { 
        public int InstallmentNumber { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal DueAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount => DueAmount - PaidAmount;
        public enInstallmentPaymentStatus PaymentStatus { get; set; } 
    }
}
