using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Apartments.Enum
{
    public enum enFinishingType : byte
    {
        [Display(Name = "بدون تشطيب")] Unfinished = 0,
        [Display(Name = "نصف تشطيب")] SemiFinished = 1,
        [Display(Name = "تشطيب كامل")] FullyFinished = 2,
        [Display(Name = "لوكس")] Lux = 3,
        [Display(Name = "سوبر لوكس")] SuperLux = 4,
        [Display(Name = "ألترا سوبر لوكس")] UltraLux = 5,
        [Display(Name = "دبل لوكس")] Deluxe = 6
    }
}
