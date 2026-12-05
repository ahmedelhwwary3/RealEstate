using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Buildings.Enums
{
    public enum enBuildingConstructionStatus:byte
    {
        [Display(Name = "تحت الإنشاء")] UnderConstruction = 1,
        [Display(Name = "مكتملة")] Completed = 2,
        [Display(Name = "متوقفة")] Stopped = 3

    }
}
