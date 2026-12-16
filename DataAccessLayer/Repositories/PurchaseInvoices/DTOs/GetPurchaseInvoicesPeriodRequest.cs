using DataAccessLayer.Repositories.SupplierPayments.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.PurchaseInvoices.DTOs
{
    public class GetPurchaseInvoicesPeriodRequest
    {
        public enSupplierPaymentStatus? PaymentStatus{ get; set; }
        public string? SearchText { get; set; }
    }
}
