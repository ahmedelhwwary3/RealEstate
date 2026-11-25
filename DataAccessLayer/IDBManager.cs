using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public interface IDBManager
    {
        //We use (using) not Generic variables for all methods for Thread safety and We here Treat with 1 DB Type (SqlServer) 
        bool IsSessionContextParameter(SqlParameter param); 
         
        Task<T?> ExecuteObjectAsync<T>(string spName) where T : class, new();
        Task<T?> ExecuteObjectAsync<T>(string spName, HashSet<SqlParameter> Parameters) where T : class, new();
        T? ExecuteObject<T>(string spName) where T : class, new();
        T? ExecuteObject<T>(string spName, HashSet<SqlParameter> Parameters) where T : class, new();
        Task<T?> ExecuteMultipleObjectAsync<T>( string spName, HashSet<SqlParameter> parameters) where T : class, new();

        bool ExecuteNonQuery(string spName);
        bool ExecuteNonQuery(string spName, HashSet<SqlParameter> Parameters);
        Task<bool> ExecuteNonQueryAsync(string spName);
        Task<bool> ExecuteNonQueryAsync(string spName, HashSet<SqlParameter> Parameters);

        List<T> ExecuteList<T>(string spName) where T : class, new();
        List<T> ExecuteList<T>(string spName, HashSet<SqlParameter> Parameters) where T : class, new();
        Task<List<T>> ExecuteListAsync<T>(string spName) where T : class, new();
        Task<List<T>> ExecuteListAsync<T>(string spName, HashSet<SqlParameter> Parameters) where T : class, new();
         

       
    }
}
