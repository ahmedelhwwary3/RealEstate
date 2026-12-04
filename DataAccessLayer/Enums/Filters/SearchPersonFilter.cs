using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Enums.Filters
{
    public enum enSearchPersonFilter
    {
        [Display(Name = "رقم التليفون")]
        Phone=1,
        [Display(Name = "Id")]
        PersonId =2,
        [Display(Name = "الرقم القومي")]
        NationalId =3 

    }
}
