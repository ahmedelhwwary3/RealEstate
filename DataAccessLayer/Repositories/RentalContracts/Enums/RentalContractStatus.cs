using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.RentalContracts.Enums
{
    public enum enRentalContractStatus : byte
    {
        [Display(Name = "ساري")] Active = 1,
        [Display(Name = "منتهي")] Expired = 2,
        [Display(Name = "أُنهي مبكراً")] TerminatedEarly = 3
    }
}
