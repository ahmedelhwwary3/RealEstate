using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Helpers
{
    public static class Extensions
    {
        public static void AddSQLParameter(this HashSet<SqlParameter> Parameters
            , string Key, object Value, bool IsInput = true)
        {
            SqlParameter param = new SqlParameter(Key, Value);
            param.Direction = IsInput ? ParameterDirection.Input : ParameterDirection.Output;
            Parameters?.Add(param);
        }
    }
}
