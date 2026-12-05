using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Apartments.Enum
{ 
    public enum enBlockStatus : byte
    {
        [Display(Name = "غير محجوبة")] None = 0,
        [Display(Name = "محجوبة للبيع")] Sale = 1,
        [Display(Name = "محجوبة للإيجار")] Rent = 2,
        [Display(Name = "غير نشطة")] Inactive =3
    }
}
