using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using DevOpsTicketSystem.DTOs;
using Microsoft.Extensions.Logging;

namespace DevOpsTicketSystem.Services
{
    /// <summary>
    /// Client for connecting to external SQL Server databases
    /// </summary>
    public interface IExternalSqlClient
    {
        Task<bool> TestConnectionAsync(string connectionString);
        Task<List<TableInfo>> GetTablesAsync(string connectionString);
        Task<List<ColumnInfo>> GetTableColumnsAsync(string connectionString, string tableName);
        Task<List<Dictionary<string, object>>> ExecuteQueryAsync(string connectionString, string query, int maxRows = 100);
        Task<string> GetServerVersionAsync(string connectionString);
        Task<int> GetTableRowCountAsync(string connectionString, string tableName);
    }

    public class ExternalSqlClient : IExternalSqlClient
    {
        private readonly ILogger<ExternalSqlClient> _logger;
        private const int DefaultCommandTimeout = 30; // seconds

        public ExternalSqlClient(ILogger<ExternalSqlClient> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Test connection to external SQL Server
        /// </summary>
        public async Task<bool> TestConnectionAsync(string connectionString)
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                return connection.State == ConnectionState.Open;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to test SQL connection");
                return false;
            }
        }

        /// <summary>
        /// Get server version information
        /// </summary>
        public async Task<string> GetServerVersionAsync(string connectionString)
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                
                using var command = new SqlCommand("SELECT @@VERSION", connection);
                var version = await command.ExecuteScalarAsync();
                return version?.ToString() ?? "Unknown";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get server version");
                throw;
            }
        }

        /// <summary>
        /// Get list of tables and views from external database
        /// </summary>
        public async Task<List<TableInfo>> GetTablesAsync(string connectionString)
        {
            try
            {
                var tables = new List<TableInfo>();

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                var query = @"
                    SELECT 
                        TABLE_SCHEMA AS [Schema],
                        TABLE_NAME AS TableName,
                        TABLE_TYPE AS Type
                    FROM INFORMATION_SCHEMA.TABLES
                    WHERE TABLE_TYPE IN ('BASE TABLE', 'VIEW')
                    ORDER BY TABLE_SCHEMA, TABLE_NAME";

                using var command = new SqlCommand(query, connection)
                {
                    CommandTimeout = DefaultCommandTimeout
                };

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var tableInfo = new TableInfo
                    {
                        Schema = reader.GetString(0),
                        TableName = reader.GetString(1),
                        Type = reader.GetString(2) == "BASE TABLE" ? "Table" : "View"
                    };

                    tables.Add(tableInfo);
                }

                // Get row counts for tables (not views)
                foreach (var table in tables.Where(t => t.Type == "Table"))
                {
                    try
                    {
                        table.RowCount = await GetTableRowCountAsync(connectionString, 
                            $"[{table.Schema}].[{table.TableName}]");
                    }
                    catch
                    {
                        // If we can't get row count, just continue
                        table.RowCount = null;
                    }
                }

                return tables;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get tables from external database");
                throw;
            }
        }

        /// <summary>
        /// Get columns for a specific table
        /// </summary>
        public async Task<List<ColumnInfo>> GetTableColumnsAsync(string connectionString, string tableName)
        {
            try
            {
                var columns = new List<ColumnInfo>();

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                // Parse schema and table name
                var parts = tableName.Replace("[", "").Replace("]", "").Split('.');
                var schema = parts.Length > 1 ? parts[0] : "dbo";
                var table = parts.Length > 1 ? parts[1] : parts[0];

                var query = @"
                    SELECT 
                        c.COLUMN_NAME,
                        c.DATA_TYPE,
                        c.IS_NULLABLE,
                        c.CHARACTER_MAXIMUM_LENGTH,
                        CASE WHEN pk.COLUMN_NAME IS NOT NULL THEN 1 ELSE 0 END AS IsPrimaryKey
                    FROM INFORMATION_SCHEMA.COLUMNS c
                    LEFT JOIN (
                        SELECT ku.COLUMN_NAME
                        FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
                        JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE ku
                            ON tc.CONSTRAINT_NAME = ku.CONSTRAINT_NAME
                        WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
                            AND tc.TABLE_SCHEMA = @Schema
                            AND tc.TABLE_NAME = @Table
                    ) pk ON c.COLUMN_NAME = pk.COLUMN_NAME
                    WHERE c.TABLE_SCHEMA = @Schema 
                        AND c.TABLE_NAME = @Table
                    ORDER BY c.ORDINAL_POSITION";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Schema", schema);
                command.Parameters.AddWithValue("@Table", table);
                command.CommandTimeout = DefaultCommandTimeout;

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    columns.Add(new ColumnInfo
                    {
                        ColumnName = reader.GetString(0),
                        DataType = reader.GetString(1),
                        IsNullable = reader.GetString(2) == "YES",
                        MaxLength = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                        IsPrimaryKey = reader.GetInt32(4) == 1
                    });
                }

                return columns;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to get columns for table {tableName}");
                throw;
            }
        }

        /// <summary>
        /// Execute a query and return results
        /// </summary>
        public async Task<List<Dictionary<string, object>>> ExecuteQueryAsync(
            string connectionString, 
            string query, 
            int maxRows = 100)
        {
            try
            {
                var results = new List<Dictionary<string, object>>();

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                // Add TOP clause if not already present for safety
                var safeQuery = query.Trim();
                if (!safeQuery.ToUpper().Contains("TOP") && 
                    safeQuery.ToUpper().StartsWith("SELECT"))
                {
                    safeQuery = safeQuery.Insert(6, $" TOP {maxRows}");
                }

                using var command = new SqlCommand(safeQuery, connection)
                {
                    CommandTimeout = DefaultCommandTimeout
                };

                using var reader = await command.ExecuteReaderAsync();
                
                var columns = new List<string>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    columns.Add(reader.GetName(i));
                }

                int rowCount = 0;
                while (await reader.ReadAsync() && rowCount < maxRows)
                {
                    var row = new Dictionary<string, object>();
                    
                    foreach (var column in columns)
                    {
                        var value = reader[column];
                        row[column] = value == DBNull.Value ? null : value;
                    }

                    results.Add(row);
                    rowCount++;
                }

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to execute query on external database");
                throw;
            }
        }

        /// <summary>
        /// Get row count for a table
        /// </summary>
        public async Task<int> GetTableRowCountAsync(string connectionString, string tableName)
        {
            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                var query = $"SELECT COUNT(*) FROM {tableName}";
                using var command = new SqlCommand(query, connection)
                {
                    CommandTimeout = DefaultCommandTimeout
                };

                var count = await command.ExecuteScalarAsync();
                return Convert.ToInt32(count);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Failed to get row count for table {tableName}");
                return 0;
            }
        }

        /// <summary>
        /// Build connection string from components
        /// </summary>
        public static string BuildConnectionString(
            string server,
            string database,
            string username = null,
            string password = null,
            bool useWindowsAuth = false)
        {
            if (useWindowsAuth)
            {
                return $"Server={server};Database={database};Integrated Security=true;TrustServerCertificate=true;";
            }
            else
            {
                return $"Server={server};Database={database};User Id={username};Password={password};TrustServerCertificate=true;";
            }
        }

        /// <summary>
        /// Validate connection string format
        /// </summary>
        public static bool ValidateConnectionString(string connectionString)
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);
                return !string.IsNullOrEmpty(builder.DataSource) && 
                       !string.IsNullOrEmpty(builder.InitialCatalog);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sanitize table/column names to prevent SQL injection
        /// </summary>
        public static string SanitizeSqlIdentifier(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier))
                return identifier;

            // Remove any existing brackets
            identifier = identifier.Replace("[", "").Replace("]", "");

            // Validate identifier contains only allowed characters
            if (!System.Text.RegularExpressions.Regex.IsMatch(identifier, @"^[\w\s.]+$"))
            {
                throw new ArgumentException($"Invalid SQL identifier: {identifier}");
            }

            // Split by dot and bracket each part
            var parts = identifier.Split('.');
            return string.Join(".", parts.Select(p => $"[{p.Trim()}]"));
        }
    }
}
