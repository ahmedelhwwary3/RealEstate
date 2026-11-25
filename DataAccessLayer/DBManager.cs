
using Microsoft.Data.SqlClient;
using System.Collections.Concurrent;
using System.Data;
using System.Globalization;
using System.Reflection;

namespace DataAccessLayer
{
    public class DBManager : IDBManager
    {
        private readonly string? _connectionString =
            ConnectionStringProvider.GetConnectionString();

        private const string SessionContextSP = "sp_set_session_context";

        private static readonly ConcurrentDictionary<Type,
            Dictionary<string, PropertyInfo>> PropertyCache = new();

        // =========================
        // Session Context
        // =========================

        public bool IsSessionContextParameter(SqlParameter param)
        {
            return param.ParameterName == "@key" ||
                   param.ParameterName == "@value" ||
                   param.ParameterName == "@read_only";
        }

        private void AddParameters(
            SqlCommand cmd,
            SqlCommand setContextCmd,
            HashSet<SqlParameter> parameters)
        {
            foreach (SqlParameter param in parameters)
            {
                if (IsSessionContextParameter(param))
                    setContextCmd.Parameters.Add(param);
                else
                    cmd.Parameters.Add(param);
            }
        }

        private void ExecuteSessionContext(SqlCommand setContextCmd)
        {
            if (setContextCmd.Parameters.Count > 0)
                setContextCmd.ExecuteNonQuery();
        }

        private async Task ExecuteSessionContextAsync(
            SqlCommand setContextCmd)
        {
            if (setContextCmd.Parameters.Count > 0)
                await setContextCmd.ExecuteNonQueryAsync();
        }

        // =========================
        // Scalar
        // =========================

        public object? ExecuteScalar(string spName)
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);

            CN.Open();

            cmd.CommandType = CommandType.StoredProcedure;

            return cmd.ExecuteScalar();
        }

        public async Task<object?> ExecuteScalarAsync(string spName)
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);

            await CN.OpenAsync();

            cmd.CommandType = CommandType.StoredProcedure;

            return await cmd.ExecuteScalarAsync();
        }

        public object? ExecuteScalar(
            string spName,
            HashSet<SqlParameter> Parameters)
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);
            using var setContextCmd =
                new SqlCommand(SessionContextSP, CN);

            CN.Open();

            cmd.CommandType = CommandType.StoredProcedure;
            setContextCmd.CommandType = CommandType.StoredProcedure;

            AddParameters(cmd, setContextCmd, Parameters);

            ExecuteSessionContext(setContextCmd);

            return cmd.ExecuteScalar();
        }

        public async Task<object?> ExecuteScalarAsync(
            string spName,
            HashSet<SqlParameter> Parameters)
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);
            using var setContextCmd =
                new SqlCommand(SessionContextSP, CN);

            await CN.OpenAsync();

            cmd.CommandType = CommandType.StoredProcedure;
            setContextCmd.CommandType = CommandType.StoredProcedure;

            AddParameters(cmd, setContextCmd, Parameters);

            await ExecuteSessionContextAsync(setContextCmd);

            return await cmd.ExecuteScalarAsync();
        }

        // =========================
        // NonQuery
        // =========================

        public bool ExecuteNonQuery(string spName)
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);

            CN.Open();

            cmd.CommandType = CommandType.StoredProcedure;

            return cmd.ExecuteNonQuery() > 0;
        }

        public async Task<bool> ExecuteNonQueryAsync(string spName)
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);

            await CN.OpenAsync();

            cmd.CommandType = CommandType.StoredProcedure;

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public bool ExecuteNonQuery(
            string spName,
            HashSet<SqlParameter> Parameters)
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);
            using var setContextCmd =
                new SqlCommand(SessionContextSP, CN);

            CN.Open();

            cmd.CommandType = CommandType.StoredProcedure;
            setContextCmd.CommandType = CommandType.StoredProcedure;

            AddParameters(cmd, setContextCmd, Parameters);

            ExecuteSessionContext(setContextCmd);

            return cmd.ExecuteNonQuery() > 0;
        }

        public async Task<bool> ExecuteNonQueryAsync(
            string spName,
            HashSet<SqlParameter> Parameters)
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);
            using var setContextCmd =
                new SqlCommand(SessionContextSP, CN);

            await CN.OpenAsync();

            cmd.CommandType = CommandType.StoredProcedure;
            setContextCmd.CommandType = CommandType.StoredProcedure;

            AddParameters(cmd, setContextCmd, Parameters);

            await ExecuteSessionContextAsync(setContextCmd);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        // =========================
        // Automatic Mapping
        // =========================

        private static Dictionary<string, PropertyInfo>
            GetProperties(Type type)
        {
            return PropertyCache.GetOrAdd(type, t =>
                t.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                 .Where(p => p.CanWrite && p.GetIndexParameters().Length == 0)
                 .ToDictionary(
                     p => p.Name,
                     p => p,
                     StringComparer.OrdinalIgnoreCase
                 ));
        }

        private static object? ConvertValue(
            object value,
            Type targetType)
        {
            Type actualType =
                Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (actualType.IsInstanceOfType(value))
                return value;

            if (actualType.IsEnum)
            {
                if (value is string enumValue)
                    return Enum.Parse(actualType, enumValue, true);

                return Enum.ToObject(actualType, value);
            }

            if (actualType == typeof(Guid))
                return Guid.Parse(value.ToString()!);

            if (actualType == typeof(DateTimeOffset))
                return DateTimeOffset.Parse(
                    value.ToString()!,
                    CultureInfo.InvariantCulture);

            return Convert.ChangeType(
                value,
                actualType,
                CultureInfo.InvariantCulture);
        }

        private T MapToObject<T>(SqlDataReader reader)
            where T : class, new()
        {
            T obj = new T();

            var properties = GetProperties(typeof(T));

            for (int i = 0; i < reader.FieldCount; i++)
            {
                string columnName = reader.GetName(i);

                if (!properties.TryGetValue(
                    columnName, out var property))
                    continue;

                if (reader.IsDBNull(i))
                    continue;

                object value = reader.GetValue(i);

                object? convertedValue =
                    ConvertValue(value, property.PropertyType);

                property.SetValue(obj, convertedValue);
            }

            return obj;
        }

        // =========================
        // Execute Object
        // =========================

        public T? ExecuteObject<T>(string spName)
            where T : class, new()
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);

            CN.Open();

            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return MapToObject<T>(reader);
        }

        public async Task<T?> ExecuteObjectAsync<T>(string spName)
            where T : class, new()
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);

            await CN.OpenAsync();

            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return MapToObject<T>(reader);
        }

        public T? ExecuteObject<T>(
            string spName,
            HashSet<SqlParameter> Parameters)
            where T : class, new()
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);
            using var setContextCmd =
                new SqlCommand(SessionContextSP, CN);

            CN.Open();

            cmd.CommandType = CommandType.StoredProcedure;
            setContextCmd.CommandType = CommandType.StoredProcedure;

            AddParameters(cmd, setContextCmd, Parameters);

            ExecuteSessionContext(setContextCmd);

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return MapToObject<T>(reader);
        }

        public async Task<T?> ExecuteObjectAsync<T>(
            string spName,
            HashSet<SqlParameter> Parameters)
            where T : class, new()
        {
            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);
            using var setContextCmd =
                new SqlCommand(SessionContextSP, CN);

            await CN.OpenAsync();

            cmd.CommandType = CommandType.StoredProcedure;
            setContextCmd.CommandType = CommandType.StoredProcedure;

            AddParameters(cmd, setContextCmd, Parameters);

            await ExecuteSessionContextAsync(setContextCmd);

            using var reader = await cmd.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return MapToObject<T>(reader);
        }

        // =========================
        // Execute List
        // =========================

        public List<T> ExecuteList<T>(string spName)
            where T : class, new()
        {
            List<T> result = new();

            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);

            CN.Open();

            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                result.Add(MapToObject<T>(reader));

            return result;
        }

        public async Task<List<T>> ExecuteListAsync<T>(
            string spName)
            where T : class, new()
        {
            List<T> result = new();

            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);

            await CN.OpenAsync();

            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                result.Add(MapToObject<T>(reader));

            return result;
        }

        public List<T> ExecuteList<T>(
            string spName,
            HashSet<SqlParameter> Parameters)
            where T : class, new()
        {
            List<T> result = new();

            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);
            using var setContextCmd =
                new SqlCommand(SessionContextSP, CN);

            CN.Open();

            cmd.CommandType = CommandType.StoredProcedure;
            setContextCmd.CommandType = CommandType.StoredProcedure;

            AddParameters(cmd, setContextCmd, Parameters);

            ExecuteSessionContext(setContextCmd);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                result.Add(MapToObject<T>(reader));

            return result;
        }

        public async Task<List<T>> ExecuteListAsync<T>(
            string spName,
            HashSet<SqlParameter> Parameters)
            where T : class, new()
        {
            List<T> result = new();

            using var CN = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, CN);
            using var setContextCmd =
                new SqlCommand(SessionContextSP, CN);

            await CN.OpenAsync();

            cmd.CommandType = CommandType.StoredProcedure;
            setContextCmd.CommandType = CommandType.StoredProcedure;

            AddParameters(cmd, setContextCmd, Parameters);

            await ExecuteSessionContextAsync(setContextCmd);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                result.Add(MapToObject<T>(reader));

            return result;
        }
         
    }
}
