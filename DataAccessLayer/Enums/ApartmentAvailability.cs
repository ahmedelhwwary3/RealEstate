using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Enums
{
    public enum enApartmentAvailability : byte
    {
        [Display(Name = "متاحة")] Available = 1,
        [Display(Name = "مؤجرة")] Rented = 2,
        [Display(Name = "مباعة")] Sold = 3,
        [Display(Name = "مباعة ومؤجرة")] SoldAndRented = 4
    }
}
