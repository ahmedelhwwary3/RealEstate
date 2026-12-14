using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.Users.Enums
{
    public enum enUserType:byte
    {
        [Display(Name = "مدير")] Admin =1,
        [Display(Name = "موظف")] Employee =2
    }
}
