using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Apartments.Enum
{
    public enum enIsBlockStatus
    {
        [Display(Name ="غير نشطة")]
        Inactive=1,
        [Display(Name = "محجوبة للإيجار")]
        BlockedForRent = 2,
        [Display(Name = "محجوبة للبيع")]
        BlockedForSale = 3,
        [Display(Name = "متاحة")]
        Available =4
    }
}
