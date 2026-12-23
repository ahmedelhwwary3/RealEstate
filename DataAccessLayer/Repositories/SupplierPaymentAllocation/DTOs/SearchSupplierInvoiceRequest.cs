using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SupplierPaymentAllocation.DTOs
{
    public class SearchSupplierInvoiceRequest
    {
        public DateOnly? MinDate { get; set; }
        public DateOnly? MaxDate { get; set; }
        public string SearchText { get; set; }
    }
}
