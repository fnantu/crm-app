using Microsoft.Data.SqlClient;
using System.Data;

namespace CRM_uygulamas.Services
{
    public static class DatabaseHelper
    {
        public static string ConnectionString { get; private set; } = string.Empty;

        public static void Initialize(string connectionString)
        {
            ConnectionString = connectionString;
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static async Task<DataTable> ExecuteQueryAsync(string query, params SqlParameter[] parameters)
        {
            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parameters);
            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }

        public static async Task<int> ExecuteNonQueryAsync(string query, params SqlParameter[] parameters)
        {
            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parameters);
            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }

        public static async Task<object?> ExecuteScalarAsync(string query, params SqlParameter[] parameters)
        {
            using var connection = CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parameters);
            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            return result == DBNull.Value ? null : result;
        }
    }
}
