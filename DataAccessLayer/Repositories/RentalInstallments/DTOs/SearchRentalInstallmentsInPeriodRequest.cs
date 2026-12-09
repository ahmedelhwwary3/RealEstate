using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalInstallments.DTOs
{
    public class SearchRentalInstallmentsInPeriodRequest
    {
        public DateOnly MinDate { get; set; }
        public DateOnly MaxDate { get; set; }

        public string SearchText { get; set; }
        public enInstallmentPaymentStatus? InstallmentStatus { get; set; }
        public long? BuildingId { get; set; }
    }
}
