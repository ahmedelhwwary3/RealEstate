using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Helpers
{
    public class GlobalFormats
    {

        public const string Password = @"^.{6,20}$";
        public const string Phone = @"^\+?[0-9]{7,15}$";
    }
}
