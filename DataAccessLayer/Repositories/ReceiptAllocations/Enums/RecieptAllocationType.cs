using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.ReceiptAllocations.Enums
{
    public enum enReceiptAllocationType : byte
    {
        [Display(Name = "مقدم البيع بالتقسيط")] SaleDownPayment = 1,
        [Display(Name = "قسط البيع بالتقسيط")] SaleInstallment = 2,
        [Display(Name = "البيع الكاش بدون مقدم")] SaleCashPayment = 3,
        [Display(Name = "قسط إيجار")] RentalInstallment =4,
        [Display(Name = "تأمين إيجار مدفوع")] PaidRentalDeposit = 5,
        [Display(Name = "تسوية تأمين الإيجار")] RentalDepositSettlement = 6, 
    }
}
