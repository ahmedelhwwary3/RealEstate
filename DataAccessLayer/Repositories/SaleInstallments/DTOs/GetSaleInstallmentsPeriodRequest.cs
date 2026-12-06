
using DataAccessLayer.Repositories.RentalContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SaleInstallments.DTOs
{
    public class GetSaleInstallmentsPeriodRequest
    {
        public enInstallmentPaymentStatus? Status { get; set; }
        public long? BuildingId { get; set; }
        public string SearchText { get; set; }
    }
}
