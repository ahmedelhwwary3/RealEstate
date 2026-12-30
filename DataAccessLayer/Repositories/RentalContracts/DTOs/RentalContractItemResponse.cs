using DataAccessLayer.Repositories.RentalContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.RentalContracts.DTOs
{
    public class RentalContractItemResponse
    {
        public long PersonId { get; set; }
        public long ApartmentId { get; set; }
        public decimal RefundedDepositAmount { get; set; }
        public string PersonName { get; set; } = string.Empty;

        public string BuildingName { get; set; } = string.Empty;

        public long BuildingId { get; set; }

        public string ApartmentNumber { get; set; } = string.Empty;

        public long RentalContractId { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public decimal SecurityDepositAgreed { get; set; }

        public decimal RentAmount { get; set; }

        public int MonthlyInstallmentsCount { get; set; }

        public decimal TotalPaidAmount { get; set; }

        public enRentalContractStatus RentalContractStatus { get; set; }
    }
}
