using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.People.Enums
{
    public enum enPersonType
    { 
        [Display(Name ="عميل")]
        Customer = 1,
        [Display(Name ="مورد")]
        Supplier = 2,

        [Display(Name ="عميل و مورد")]
        CustomerAndSupplier = 3,
        [Display(Name = "غير محدد")]
        NotDefined = 4 
    }
}
