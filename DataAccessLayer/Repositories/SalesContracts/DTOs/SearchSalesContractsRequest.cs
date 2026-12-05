using DataAccessLayer.Repositories.SalesContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SalesContracts.DTOs
{
    public class SearchSalesContractsRequest
    {
        public long? BuildingId { get; set; }
        public DateOnly? MinDate { get; set; }
        public DateOnly? MaxDate { get; set; }
        public string SearchText { get; set; }
        public enSalePaymentType? PaymentType { get; set; }
    }
}
