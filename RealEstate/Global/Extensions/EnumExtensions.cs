using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Global.Extensions
{

    public static class EnumDisplayExtensions
    {
        private const string Unknown = "غير معروف";

        // DataGridView calls CellFormatting very often, so results are cached.
        private static readonly ConcurrentDictionary<Enum, string> Cache = new();

        /// <summary>
        /// Returns the [Display(Name = ...)] text of an enum value.
        /// - [Flags] combinations are joined with " + " (e.g. Sale | Rent).
        /// - Undefined values return "غير معروف".
        /// </summary>
        public static string GetDisplayName(this Enum value)
            => Cache.GetOrAdd(value, Resolve);

        private static string Resolve(Enum value)
        {
            Type type = value.GetType();

            // Single defined value (this also covers 0 / None)
            if (Enum.IsDefined(type, value))
                return ReadName(type, value);

            // Flags combination, e.g. Sale | Rent
            if (type.IsDefined(typeof(FlagsAttribute), false))
            {
                ulong raw = Convert.ToUInt64(value);
                ulong known = 0;
                var parts = new List<string>();

                foreach (Enum flag in Enum.GetValues(type))
                {
                    ulong f = Convert.ToUInt64(flag);
                    if (f != 0 && (raw & f) == f)
                    {
                        parts.Add(ReadName(type, flag));
                        known |= f;
                    }
                }

                // every bit must belong to a known flag
                if (parts.Count > 0 && known == raw)
                    return string.Join(" + ", parts);
            }

            return Unknown;
        }

        private static string ReadName(Type type, Enum value)
        {
            string name = value.ToString();
            var display = type.GetField(name)?.GetCustomAttribute<DisplayAttribute>();
            return display?.GetName() ?? name;
        }
    }
}
