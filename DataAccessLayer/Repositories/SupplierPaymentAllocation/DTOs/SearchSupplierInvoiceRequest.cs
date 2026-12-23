using DataAccessLayer.Repositories.SupplierPayments.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs
{
    public class SearchSupplierInvoiceRequest
    {
        public enSupplierPaymentStatus? PaymentStatus { get; set; }
        public DateOnly? MinDate { get; set; }
        public DateOnly? MaxDate { get; set; }
        public string SearchText { get; set; }
    }
}
