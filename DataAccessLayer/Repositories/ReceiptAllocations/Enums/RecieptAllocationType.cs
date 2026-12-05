using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.ReceiptAllocations.Enums
{
    public enum enReceiptAllocationType : byte
    {
        [Display(Name = "مقدم / كاش")] SaleDownPayment = 1,
        [Display(Name = "قسط بيع")] SaleInstallment = 2,
        [Display(Name = "قسط إيجار")] RentalInstallment = 3,
        [Display(Name = "تأمين إيجار")] RentalDeposit = 4
    }
}
