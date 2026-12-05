using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.Enums
{

    public enum enItemCategory : byte
    {
        [Display(Name = "أسمنت وخرسانة")] CementAndConcrete = 1,
        [Display(Name = "حديد")] Steel = 2,
        [Display(Name = "طوب ورمل")] BricksAndSand = 3,
        [Display(Name = "سباكة")] Plumbing = 4,
        [Display(Name = "كهرباء")] Electrical = 5,
        [Display(Name = "سيراميك وبلاط")] Tiles = 6,
        [Display(Name = "دهانات")] Paint = 7,
        [Display(Name = "نجارة")] Carpentry = 8,
        [Display(Name = "أخرى")] Other = 9
    }
}
