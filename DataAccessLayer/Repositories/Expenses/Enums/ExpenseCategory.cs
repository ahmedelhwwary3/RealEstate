using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Expenses.Enums
{

    public enum enExpenseCategory : byte
    {
        [Display(Name = "رواتب")] Salaries = 1,
        [Display(Name = "كهرباء ومياه")] ElectricityWater = 2,
        [Display(Name = "صيانة")] Maintenance = 3,
        [Display(Name = "نقل")] Transport = 4,
        [Display(Name = "رسوم حكومية")] GovernmentFees = 5,
        [Display(Name = "أخرى")] Other = 6
    }
}
