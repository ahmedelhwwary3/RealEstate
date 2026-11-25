using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Reports.DTOs
{
    public class RentalInstallmentBalancesReportItemResponse
    {
        public long RentalInstallmentId { get; set; }
        public long RentalContractId { get; set; }

        public long ApartmentId { get; set; }
        public long BuildingId { get; set; }

        public string BuildingName { get; set; }
        public string ApartmentNumber { get; set; }

        public long PersonId { get; set; }

        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }

        public int InstallmentNumber { get; set; }

        public DateTime PeriodStartDate { get; set; }
        public DateTime PeriodEndDate { get; set; }
        public DateTime DueDate { get; set; }

        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }

        public bool IsOverdue { get; set; }
    }
}
