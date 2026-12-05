using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.Enums
{ 
    public enum enMovementType
    {
        [Display(Name = "مشتريات")]
        Purchases = 1,

        [Display(Name = "صرف مواد")]
        IssuedMaterials = 2
    }
}
