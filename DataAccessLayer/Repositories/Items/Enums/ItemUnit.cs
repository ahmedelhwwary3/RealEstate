using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Items.Enums
{
    public enum enItemUnit
    {
        [Display(Name = "قطعة")] Piece = 1,
        [Display(Name = "كيس")] Bag = 2,
        [Display(Name = "طن")] Ton = 3,
        [Display(Name = "كجم")] Kg = 4,
        [Display(Name = "متر")] Meter = 5,
        [Display(Name = "متر مربع")] SquareMeter = 6,
        [Display(Name = "متر مكعب")] CubicMeter = 7,
        [Display(Name = "لتر")] Liter = 8,
        [Display(Name = "علبة")] Box = 9,
        [Display(Name = "أخرى")] Other = 10
    }
}
