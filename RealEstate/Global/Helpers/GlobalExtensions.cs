using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Global.Helpers
{

    public static class GlobalExtensions
    {
        public static string ToPercentageString(this int value)
        {
            return value.ToString("N2") + " %";
        }

        public static string ToPercentageString(this decimal value)
        {
            return value.ToString("N2") + " %";
        }

        public static string ToPercentageString(this long value)
        {
            return value.ToString("N2") + " %";
        }
    }

}
