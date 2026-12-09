using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalInstallments.DTOs
{
    public class RentalContractInstallmentItemResponse
    {
        public int InstallmentNumber { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly PeriodStartDate  { get; set; }
        public DateOnly PeriodEndDate { get; set; }
        public decimal DueAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount => DueAmount - PaidAmount;
        public enInstallmentPaymentStatus PayStatus { get; set; }
    }
}
