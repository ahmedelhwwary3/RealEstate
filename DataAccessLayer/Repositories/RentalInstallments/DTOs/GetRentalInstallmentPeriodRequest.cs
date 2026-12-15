using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalInstallments.DTOs
{
    public class GetRentalInstallmentPeriodRequest
    {
        public enInstallmentPaymentStatus? PaymentStatus { get; set; }
        public long? BuildingId { get; set; }
        public string? SearchText { get; set; }
    }
}
