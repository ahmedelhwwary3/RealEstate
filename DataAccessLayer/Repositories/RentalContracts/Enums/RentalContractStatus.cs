using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.Enums
{
    public enum enRentalContractStatus
    {
        [Display(Name = "لم يبدأ")]
        Upcoming=0,
        [Display(Name = "نشط")]
        Active =1,
        [Display(Name = "منتهي")]
        Expired =2,
        [Display(Name = "منتهي مبكرًا")]
        Terminated =3
    }
}
