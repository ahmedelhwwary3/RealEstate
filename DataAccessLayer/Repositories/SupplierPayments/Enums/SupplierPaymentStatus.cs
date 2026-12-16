using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SupplierPayments.Enums
{
    public enum enSupplierPaymentStatus
    {
        [Display(Name ="مدفوع بالكامل")]
        FullPaid=0,

        [Display(Name = "مدفوع جزئياَ")]
        ParitalPaid =1,
        [Display(Name = "غير مدفوع")]
        Unpaid =2
    }
}
