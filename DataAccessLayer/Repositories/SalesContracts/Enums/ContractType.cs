using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.SalesContracts.Enums
{
    public enum enContractType : byte
    {
        [Display(Name ="إيجار")]
        Rental = 0,
        [Display(Name = "بيع")]
        Sale = 1
    }
}
