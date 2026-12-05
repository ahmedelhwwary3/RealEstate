using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.SalesContracts.Enums
{
    public enum enSalePaymentType : byte
    {
        [Display(Name ="كاش")]
        Cash = 1,

        [Display(Name ="تقسيط")]
        Installments = 2
    }
}
