using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.Enums
{
    public enum enInstallmentPaymentStatus : byte
    {
        [Display(Name = "في الانتظار")]
        Pending = 1,

        [Display(Name = "مدفوع جزئياً")]
        PartiallyPaid = 2,

        [Display(Name = "مدفوع")]
        Paid = 3,

        [Display(Name = "متأخر")]
        Overdue = 4,

        [Display(Name = "متأخر - مدفوع جزئياً")]
        PartiallyPaidOverdue = 5
    }
}
