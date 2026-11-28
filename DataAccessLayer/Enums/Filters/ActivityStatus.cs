using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Enums.Filters
{
    public enum enActivityStatus
    {
        [Display(Name = "الكل")]
        All =-1,
        [Display(Name = "نشط")]
        Active =1,
        [Display(Name = "غير نشط")]
        Inactive =2
    }
}
