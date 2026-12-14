using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.People.Enums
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
