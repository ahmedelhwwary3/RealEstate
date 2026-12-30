using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.RentalContracts.Enums
{
    public enum enRentalContractStatus
    {
        [Display(Name = "لم يبدأ")]
        Upcoming=0,

        [Display(Name = "نشط")]
        Active =1,

        [Display(Name = "منتهي في انتظار التسليم")]
        ExpiredToReturn =2,

        [Display(Name = "منتهي مبكرًا و في انتظار التسليم")]
        Terminated =3,

        [Display(Name = "تم التسليم و لم يتم التسوية")]
        ReturnedAndNotDepositSettlement = 4,

        [Display(Name = " تم التسليم والتسوية")]
        ReturnedAndDepositSettled = 5,
    }
}
