using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.RentalInstallments.DTOs
{
    public class RentalInstallmentInPeriodItemResponse
    {
        public decimal PaidAmount { get; set; }

        public decimal RemainingAmount => Amount - PaidAmount;

        public long ApartmentId { get; set; }

        public long RentalInstallmentId { get; set; }

        public long RentalContractId { get; set; }

        public int InstallmentNumber { get; set; }

        public DateOnly PeriodStartDate { get; set; }

        public DateOnly PeriodEndDate { get; set; }

        public DateOnly DueDate { get; set; }

        public decimal Amount { get; set; }
        public long BuildingId { get; set; }
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public string BuildingName { get; set; }
        public enInstallmentPaymentStatus PayingStatus { get; set; }

    }
}
