using DataAccessLayer.Repositories.Expenses.Enums;
using DataAccessLayer.Repositories.RentalContracts.Enums;
using DataAccessLayer.Repositories.SalesContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SaleInstallments.DTOs
{
    public class SearchSaleInstallmentsRequest
    {
        public DateOnly MinDate { get; set; }
        public DateOnly MaxDate { get; set; }

        public string SearchText { get; set; }
        public enInstallmentPaymentStatus? InstallmentStatus { get; set; }
        public long? BuildingId { get; set; }
    }
}
