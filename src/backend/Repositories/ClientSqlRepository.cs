using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.Json;
using System.Threading.Tasks;
using DevOpsTicketSystem.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DevOpsTicketSystem.Repositories
{
    public interface IClientSqlRepository
    {
        Task<List<ClientSqlConfigDto>> GetConfigsAsync(bool? isEnabled = null);
        Task<ClientSqlConfigDto> GetConfigAsync(int configId);
        Task<ClientSqlConfigDto> UpsertConfigAsync(UpsertClientSqlConfigRequest request, int userId);
        Task<bool> DeleteConfigAsync(int configId);
        Task<int> LogSyncAsync(LogClientSqlSyncRequest request, int? userId = null);
        Task<(List<ClientSqlSyncLogDto> Logs, int TotalCount)> GetSyncLogsAsync(int? configId, int pageNumber, int pageSize);
        Task UpdateTestStatusAsync(int configId, bool success, string message);
        Task UpdateNextSyncAsync(int configId, DateTime nextSyncAt);
        Task<List<ClientSqlConfigDto>> GetConfigsDueForSyncAsync();
    }

    public class ClientSqlRepository : IClientSqlRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<ClientSqlRepository> _logger;

        public ClientSqlRepository(IConfiguration configuration, ILogger<ClientSqlRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        /// <summary>
        /// Get all SQL configurations
        /// </summary>
        public async Task<List<ClientSqlConfigDto>> GetConfigsAsync(bool? isEnabled = null)
        {
            try
            {
                var configs = new List<ClientSqlConfigDto>();

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetClientSqlConfigs", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@IsEnabled", (object)isEnabled ?? DBNull.Value);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    configs.Add(MapConfigFromReader(reader));
                }

                return configs;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting client SQL configs");
                throw;
            }
        }

        /// <summary>
        /// Get single SQL configuration
        /// </summary>
        public async Task<ClientSqlConfigDto> GetConfigAsync(int configId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetClientSqlConfig", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@ConfigId", configId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapConfigFromReader(reader);
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting client SQL config {configId}");
                throw;
            }
        }

        /// <summary>
        /// Create or update SQL configuration
        /// </summary>
        public async Task<ClientSqlConfigDto> UpsertConfigAsync(UpsertClientSqlConfigRequest request, int userId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UpsertClientSqlConfig", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@ConfigId", (object)request.ConfigId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Name", request.Name);
                command.Parameters.AddWithValue("@IsEnabled", request.IsEnabled);
                command.Parameters.AddWithValue("@ConnectionString", (object)request.ConnectionString ?? DBNull.Value);
                command.Parameters.AddWithValue("@ServerAddress", request.ServerAddress);
                command.Parameters.AddWithValue("@DatabaseName", request.DatabaseName);
                command.Parameters.AddWithValue("@Username", (object)request.Username ?? DBNull.Value);
                command.Parameters.AddWithValue("@Password", (object)request.Password ?? DBNull.Value);
                command.Parameters.AddWithValue("@UseWindowsAuth", request.UseWindowsAuth);
                command.Parameters.AddWithValue("@QueryType", request.QueryType ?? "table");
                command.Parameters.AddWithValue("@SourceTableOrQuery", request.SourceTableOrQuery);
                command.Parameters.AddWithValue("@FieldMappings", 
                    request.FieldMappings != null 
                        ? JsonSerializer.Serialize(request.FieldMappings) 
                        : "{}");
                command.Parameters.AddWithValue("@SyncSchedule", request.SyncSchedule ?? "manual");
                command.Parameters.AddWithValue("@UserId", userId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapConfigFromReader(reader);
                }

                throw new Exception("Failed to upsert client SQL config");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting client SQL config");
                throw;
            }
        }

        /// <summary>
        /// Delete SQL configuration
        /// </summary>
        public async Task<bool> DeleteConfigAsync(int configId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_DeleteClientSqlConfig", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@ConfigId", configId);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting client SQL config {configId}");
                throw;
            }
        }

        /// <summary>
        /// Log a sync operation
        /// </summary>
        public async Task<int> LogSyncAsync(LogClientSqlSyncRequest request, int? userId = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_LogClientSqlSync", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@ConfigId", request.ConfigId);
                command.Parameters.AddWithValue("@SyncType", request.SyncType);
                command.Parameters.AddWithValue("@Success", request.Success);
                command.Parameters.AddWithValue("@RecordsFetched", request.RecordsFetched);
                command.Parameters.AddWithValue("@RecordsCreated", request.RecordsCreated);
                command.Parameters.AddWithValue("@RecordsUpdated", request.RecordsUpdated);
                command.Parameters.AddWithValue("@RecordsSkipped", request.RecordsSkipped);
                command.Parameters.AddWithValue("@RecordsFailed", request.RecordsFailed);
                command.Parameters.AddWithValue("@ErrorMessage", (object)request.ErrorMessage ?? DBNull.Value);
                command.Parameters.AddWithValue("@QueryExecuted", (object)request.QueryExecuted ?? DBNull.Value);
                command.Parameters.AddWithValue("@DurationMs", (object)request.DurationMs ?? DBNull.Value);
                command.Parameters.AddWithValue("@UserId", (object)userId ?? DBNull.Value);
                command.Parameters.AddWithValue("@TriggeredBy", request.TriggeredBy ?? "manual");

                await connection.OpenAsync();
                var syncLogId = await command.ExecuteScalarAsync();

                return Convert.ToInt32(syncLogId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging client SQL sync");
                throw;
            }
        }

        /// <summary>
        /// Get sync logs with pagination
        /// </summary>
        public async Task<(List<ClientSqlSyncLogDto> Logs, int TotalCount)> GetSyncLogsAsync(
            int? configId,
            int pageNumber,
            int pageSize)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetClientSqlSyncLogs", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@ConfigId", (object)configId ?? DBNull.Value);
                command.Parameters.AddWithValue("@PageNumber", pageNumber);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var logs = new List<ClientSqlSyncLogDto>();
                while (await reader.ReadAsync())
                {
                    logs.Add(new ClientSqlSyncLogDto
                    {
                        SyncLogId = reader.GetInt32(reader.GetOrdinal("SyncLogId")),
                        ConfigId = reader.GetInt32(reader.GetOrdinal("ConfigId")),
                        ConfigName = reader.GetString(reader.GetOrdinal("ConfigName")),
                        SyncType = reader.GetString(reader.GetOrdinal("SyncType")),
                        Success = reader.GetBoolean(reader.GetOrdinal("Success")),
                        RecordsFetched = reader.GetInt32(reader.GetOrdinal("RecordsFetched")),
                        RecordsCreated = reader.GetInt32(reader.GetOrdinal("RecordsCreated")),
                        RecordsUpdated = reader.GetInt32(reader.GetOrdinal("RecordsUpdated")),
                        RecordsSkipped = reader.GetInt32(reader.GetOrdinal("RecordsSkipped")),
                        RecordsFailed = reader.GetInt32(reader.GetOrdinal("RecordsFailed")),
                        ErrorMessage = reader.IsDBNull(reader.GetOrdinal("ErrorMessage")) 
                            ? null 
                            : reader.GetString(reader.GetOrdinal("ErrorMessage")),
                        QueryExecuted = reader.IsDBNull(reader.GetOrdinal("QueryExecuted")) 
                            ? null 
                            : reader.GetString(reader.GetOrdinal("QueryExecuted")),
                        DurationMs = reader.IsDBNull(reader.GetOrdinal("DurationMs")) 
                            ? null 
                            : reader.GetInt32(reader.GetOrdinal("DurationMs")),
                        TriggeredByUserId = reader.IsDBNull(reader.GetOrdinal("TriggeredByUserId")) 
                            ? null 
                            : reader.GetInt32(reader.GetOrdinal("TriggeredByUserId")),
                        TriggeredByUserName = reader.IsDBNull(reader.GetOrdinal("TriggeredByUserName")) 
                            ? null 
                            : reader.GetString(reader.GetOrdinal("TriggeredByUserName")),
                        TriggeredBy = reader.GetString(reader.GetOrdinal("TriggeredBy")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                    });
                }

                // Get total count
                int totalCount = 0;
                if (await reader.NextResultAsync() && await reader.ReadAsync())
                {
                    totalCount = reader.GetInt32(0);
                }

                return (logs, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting client SQL sync logs");
                throw;
            }
        }

        /// <summary>
        /// Update test connection status
        /// </summary>
        public async Task UpdateTestStatusAsync(int configId, bool success, string message)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UpdateClientSqlTestStatus", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@ConfigId", configId);
                command.Parameters.AddWithValue("@Success", success);
                command.Parameters.AddWithValue("@Message", (object)message ?? DBNull.Value);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating test status for config {configId}");
                throw;
            }
        }

        /// <summary>
        /// Update next sync time
        /// </summary>
        public async Task UpdateNextSyncAsync(int configId, DateTime nextSyncAt)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UpdateClientSqlNextSync", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@ConfigId", configId);
                command.Parameters.AddWithValue("@NextSyncAt", nextSyncAt);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating next sync for config {configId}");
                throw;
            }
        }

        /// <summary>
        /// Get configurations due for sync
        /// </summary>
        public async Task<List<ClientSqlConfigDto>> GetConfigsDueForSyncAsync()
        {
            try
            {
                var configs = new List<ClientSqlConfigDto>();

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetClientSqlConfigsDueForSync", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    configs.Add(MapConfigFromReader(reader));
                }

                return configs;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting configs due for sync");
                throw;
            }
        }

        /// <summary>
        /// Map configuration from SqlDataReader
        /// </summary>
        private ClientSqlConfigDto MapConfigFromReader(SqlDataReader reader)
        {
            return new ClientSqlConfigDto
            {
                ConfigId = reader.GetInt32(reader.GetOrdinal("ConfigId")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                IsEnabled = reader.GetBoolean(reader.GetOrdinal("IsEnabled")),
                ConnectionString = reader.GetString(reader.GetOrdinal("ConnectionString")),
                ServerAddress = reader.GetString(reader.GetOrdinal("ServerAddress")),
                DatabaseName = reader.GetString(reader.GetOrdinal("DatabaseName")),
                Username = reader.IsDBNull(reader.GetOrdinal("Username")) 
                    ? null 
                    : reader.GetString(reader.GetOrdinal("Username")),
                Password = reader.IsDBNull(reader.GetOrdinal("Password")) 
                    ? null 
                    : reader.GetString(reader.GetOrdinal("Password")),
                UseWindowsAuth = reader.GetBoolean(reader.GetOrdinal("UseWindowsAuth")),
                QueryType = reader.GetString(reader.GetOrdinal("QueryType")),
                SourceTableOrQuery = reader.GetString(reader.GetOrdinal("SourceTableOrQuery")),
                FieldMappings = ParseJsonToDictionary(
                    reader.IsDBNull(reader.GetOrdinal("FieldMappings")) 
                        ? null 
                        : reader.GetString(reader.GetOrdinal("FieldMappings"))),
                SyncSchedule = reader.GetString(reader.GetOrdinal("SyncSchedule")),
                LastSyncAt = reader.IsDBNull(reader.GetOrdinal("LastSyncAt")) 
                    ? null 
                    : reader.GetDateTime(reader.GetOrdinal("LastSyncAt")),
                NextSyncAt = reader.IsDBNull(reader.GetOrdinal("NextSyncAt")) 
                    ? null 
                    : reader.GetDateTime(reader.GetOrdinal("NextSyncAt")),
                SyncStatus = reader.IsDBNull(reader.GetOrdinal("SyncStatus")) 
                    ? null 
                    : reader.GetString(reader.GetOrdinal("SyncStatus")),
                CreatedByUserId = reader.GetInt32(reader.GetOrdinal("CreatedByUserId")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                LastTestAt = reader.IsDBNull(reader.GetOrdinal("LastTestAt")) 
                    ? null 
                    : reader.GetDateTime(reader.GetOrdinal("LastTestAt")),
                LastTestStatus = reader.IsDBNull(reader.GetOrdinal("LastTestStatus")) 
                    ? null 
                    : reader.GetBoolean(reader.GetOrdinal("LastTestStatus")),
                LastTestMessage = reader.IsDBNull(reader.GetOrdinal("LastTestMessage")) 
                    ? null 
                    : reader.GetString(reader.GetOrdinal("LastTestMessage"))
            };
        }

        /// <summary>
        /// Helper method to parse JSON string to dictionary
        /// </summary>
        private Dictionary<string, string> ParseJsonToDictionary(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new Dictionary<string, string>();

            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            }
            catch
            {
                return new Dictionary<string, string>();
            }
        }
    }
}
