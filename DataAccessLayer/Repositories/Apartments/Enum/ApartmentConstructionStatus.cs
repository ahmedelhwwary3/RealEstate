using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Apartments.Enum
{
    public enum enApartmentConstructionStatus : byte
    {
        [Display(Name = "لم يبدأ الإنشاء")] NotStarted = 0,
        [Display(Name = "تحت الإنشاء")] UnderConstruction = 1,
        [Display(Name = "اكتمل الهيكل الخرساني")] StructureCompleted = 2,
        [Display(Name = "اكتمل المباني (الطوب)")] BrickworkCompleted = 3,
        [Display(Name = "اكتملت المحارة")] PlasteringCompleted = 4,
        [Display(Name = "جاري التشطيب")] FinishingInProgress = 5,
        [Display(Name = "اكتمل الإنشاء والتشطيب")] Completed = 6
    }
}
