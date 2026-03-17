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
    public interface IZohoRepository
    {
        Task<ZohoConfigDto> GetConfigAsync();
        Task<ZohoConfigDto> UpsertConfigAsync(UpsertZohoConfigRequest request, int userId);
        Task<ZohoTicketLinkDto> CreateTicketLinkAsync(int ticketId, string zohoTicketId, string zohoTicketNumber, string zohoTicketUrl);
        Task<ZohoTicketLinkDto> GetTicketLinkAsync(int ticketId);
        Task UpdateTicketLinkStatusAsync(int ticketId, string syncStatus, string syncError = null);
        Task<int> LogSyncAsync(LogZohoSyncRequest request, int? userId = null);
        Task<(List<ZohoSyncLogDto> Logs, int TotalCount)> GetSyncLogsAsync(int? ticketId, int pageNumber, int pageSize);
        Task UpdateTestStatusAsync(int configId, bool success, string message);
    }

    public class ZohoRepository : IZohoRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<ZohoRepository> _logger;

        public ZohoRepository(IConfiguration configuration, ILogger<ZohoRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        /// <summary>
        /// Get active Zoho configuration
        /// </summary>
        public async Task<ZohoConfigDto> GetConfigAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetZohoConfig", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new ZohoConfigDto
                    {
                        ConfigId = reader.GetInt32("ConfigId"),
                        Name = reader.GetString("Name"),
                        IsEnabled = reader.GetBoolean("IsEnabled"),
                        OrganizationId = reader.GetString("OrganizationId"),
                        DepartmentId = reader.IsDBNull("DepartmentId") ? null : reader.GetString("DepartmentId"),
                        ApiToken = reader.GetString("ApiToken"),
                        Email = reader.GetString("Email"),
                        DataCenter = reader.GetString("DataCenter"),
                        CustomFieldMappings = ParseJsonToDictionary(reader.IsDBNull("CustomFieldMappings") 
                            ? null 
                            : reader.GetString("CustomFieldMappings")),
                        CreatedByUserId = reader.GetInt32("CreatedByUserId"),
                        CreatedAt = reader.GetDateTime("CreatedAt"),
                        UpdatedAt = reader.GetDateTime("UpdatedAt"),
                        LastSyncAt = reader.IsDBNull("LastSyncAt") ? null : reader.GetDateTime("LastSyncAt"),
                        LastTestAt = reader.IsDBNull("LastTestAt") ? null : reader.GetDateTime("LastTestAt"),
                        LastTestStatus = reader.IsDBNull("LastTestStatus") ? null : reader.GetBoolean("LastTestStatus"),
                        LastTestMessage = reader.IsDBNull("LastTestMessage") ? null : reader.GetString("LastTestMessage")
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Zoho config");
                throw;
            }
        }

        /// <summary>
        /// Create or update Zoho configuration
        /// </summary>
        public async Task<ZohoConfigDto> UpsertConfigAsync(UpsertZohoConfigRequest request, int userId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UpsertZohoConfig", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@ConfigId", (object)request.ConfigId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Name", request.Name);
                command.Parameters.AddWithValue("@IsEnabled", request.IsEnabled);
                command.Parameters.AddWithValue("@OrganizationId", request.OrganizationId);
                command.Parameters.AddWithValue("@DepartmentId", (object)request.DepartmentId ?? DBNull.Value);
                command.Parameters.AddWithValue("@ApiToken", request.ApiToken);
                command.Parameters.AddWithValue("@Email", request.Email);
                command.Parameters.AddWithValue("@DataCenter", request.DataCenter ?? "com");
                command.Parameters.AddWithValue("@CustomFieldMappings", 
                    request.CustomFieldMappings != null 
                        ? JsonSerializer.Serialize(request.CustomFieldMappings) 
                        : DBNull.Value);
                command.Parameters.AddWithValue("@UserId", userId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new ZohoConfigDto
                    {
                        ConfigId = reader.GetInt32("ConfigId"),
                        Name = reader.GetString("Name"),
                        IsEnabled = reader.GetBoolean("IsEnabled"),
                        OrganizationId = reader.GetString("OrganizationId"),
                        DepartmentId = reader.IsDBNull("DepartmentId") ? null : reader.GetString("DepartmentId"),
                        ApiToken = reader.GetString("ApiToken"),
                        Email = reader.GetString("Email"),
                        DataCenter = reader.GetString("DataCenter"),
                        CustomFieldMappings = ParseJsonToDictionary(reader.IsDBNull("CustomFieldMappings") 
                            ? null 
                            : reader.GetString("CustomFieldMappings")),
                        CreatedByUserId = reader.GetInt32("CreatedByUserId"),
                        CreatedAt = reader.GetDateTime("CreatedAt"),
                        UpdatedAt = reader.GetDateTime("UpdatedAt"),
                        LastSyncAt = reader.IsDBNull("LastSyncAt") ? null : reader.GetDateTime("LastSyncAt"),
                        LastTestAt = reader.IsDBNull("LastTestAt") ? null : reader.GetDateTime("LastTestAt"),
                        LastTestStatus = reader.IsDBNull("LastTestStatus") ? null : reader.GetBoolean("LastTestStatus"),
                        LastTestMessage = reader.IsDBNull("LastTestMessage") ? null : reader.GetString("LastTestMessage")
                    };
                }

                throw new Exception("Failed to upsert Zoho config");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting Zoho config");
                throw;
            }
        }

        /// <summary>
        /// Create a link between internal ticket and Zoho ticket
        /// </summary>
        public async Task<ZohoTicketLinkDto> CreateTicketLinkAsync(
            int ticketId, 
            string zohoTicketId, 
            string zohoTicketNumber, 
            string zohoTicketUrl)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_CreateZohoTicketLink", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TicketId", ticketId);
                command.Parameters.AddWithValue("@ZohoTicketId", zohoTicketId);
                command.Parameters.AddWithValue("@ZohoTicketNumber", (object)zohoTicketNumber ?? DBNull.Value);
                command.Parameters.AddWithValue("@ZohoTicketUrl", (object)zohoTicketUrl ?? DBNull.Value);
                command.Parameters.AddWithValue("@SyncStatus", "synced");
                command.Parameters.AddWithValue("@SyncDirection", "to_zoho");

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new ZohoTicketLinkDto
                    {
                        LinkId = reader.GetInt32("LinkId"),
                        TicketId = reader.GetInt32("TicketId"),
                        ZohoTicketId = reader.GetString("ZohoTicketId"),
                        ZohoTicketNumber = reader.IsDBNull("ZohoTicketNumber") ? null : reader.GetString("ZohoTicketNumber"),
                        ZohoTicketUrl = reader.IsDBNull("ZohoTicketUrl") ? null : reader.GetString("ZohoTicketUrl"),
                        SyncStatus = reader.GetString("SyncStatus"),
                        SyncDirection = reader.GetString("SyncDirection"),
                        LastSyncedAt = reader.IsDBNull("LastSyncedAt") ? null : reader.GetDateTime("LastSyncedAt"),
                        SyncError = reader.IsDBNull("SyncError") ? null : reader.GetString("SyncError"),
                        SyncAttempts = reader.GetInt32("SyncAttempts"),
                        CreatedAt = reader.GetDateTime("CreatedAt"),
                        UpdatedAt = reader.GetDateTime("UpdatedAt")
                    };
                }

                throw new Exception("Failed to create Zoho ticket link");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating Zoho ticket link for ticket {ticketId}");
                throw;
            }
        }

        /// <summary>
        /// Get Zoho ticket link by ticket ID
        /// </summary>
        public async Task<ZohoTicketLinkDto> GetTicketLinkAsync(int ticketId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetZohoTicketLink", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TicketId", ticketId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new ZohoTicketLinkDto
                    {
                        LinkId = reader.GetInt32("LinkId"),
                        TicketId = reader.GetInt32("TicketId"),
                        ZohoTicketId = reader.GetString("ZohoTicketId"),
                        ZohoTicketNumber = reader.IsDBNull("ZohoTicketNumber") ? null : reader.GetString("ZohoTicketNumber"),
                        ZohoTicketUrl = reader.IsDBNull("ZohoTicketUrl") ? null : reader.GetString("ZohoTicketUrl"),
                        SyncStatus = reader.GetString("SyncStatus"),
                        SyncDirection = reader.GetString("SyncDirection"),
                        LastSyncedAt = reader.IsDBNull("LastSyncedAt") ? null : reader.GetDateTime("LastSyncedAt"),
                        SyncError = reader.IsDBNull("SyncError") ? null : reader.GetString("SyncError"),
                        SyncAttempts = reader.GetInt32("SyncAttempts"),
                        CreatedAt = reader.GetDateTime("CreatedAt"),
                        UpdatedAt = reader.GetDateTime("UpdatedAt")
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting Zoho ticket link for ticket {ticketId}");
                throw;
            }
        }

        /// <summary>
        /// Update sync status of a Zoho ticket link
        /// </summary>
        public async Task UpdateTicketLinkStatusAsync(int ticketId, string syncStatus, string syncError = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UpdateZohoTicketLinkStatus", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TicketId", ticketId);
                command.Parameters.AddWithValue("@SyncStatus", syncStatus);
                command.Parameters.AddWithValue("@SyncError", (object)syncError ?? DBNull.Value);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating Zoho ticket link status for ticket {ticketId}");
                throw;
            }
        }

        /// <summary>
        /// Log a Zoho sync operation
        /// </summary>
        public async Task<int> LogSyncAsync(LogZohoSyncRequest request, int? userId = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_LogZohoSync", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TicketId", (object)request.TicketId ?? DBNull.Value);
                command.Parameters.AddWithValue("@ZohoTicketId", (object)request.ZohoTicketId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Action", request.Action);
                command.Parameters.AddWithValue("@Direction", request.Direction);
                command.Parameters.AddWithValue("@Success", request.Success);
                command.Parameters.AddWithValue("@RequestData", (object)request.RequestData ?? DBNull.Value);
                command.Parameters.AddWithValue("@ResponseData", (object)request.ResponseData ?? DBNull.Value);
                command.Parameters.AddWithValue("@ErrorMessage", (object)request.ErrorMessage ?? DBNull.Value);
                command.Parameters.AddWithValue("@HttpStatusCode", (object)request.HttpStatusCode ?? DBNull.Value);
                command.Parameters.AddWithValue("@DurationMs", (object)request.DurationMs ?? DBNull.Value);
                command.Parameters.AddWithValue("@UserId", (object)userId ?? DBNull.Value);

                await connection.OpenAsync();
                var syncLogId = await command.ExecuteScalarAsync();
                
                return Convert.ToInt32(syncLogId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging Zoho sync");
                throw;
            }
        }

        /// <summary>
        /// Get sync logs with pagination
        /// </summary>
        public async Task<(List<ZohoSyncLogDto> Logs, int TotalCount)> GetSyncLogsAsync(
            int? ticketId, 
            int pageNumber, 
            int pageSize)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetZohoSyncLogs", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TicketId", (object)ticketId ?? DBNull.Value);
                command.Parameters.AddWithValue("@PageNumber", pageNumber);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var logs = new List<ZohoSyncLogDto>();
                while (await reader.ReadAsync())
                {
                    logs.Add(new ZohoSyncLogDto
                    {
                        SyncLogId = reader.GetInt32("SyncLogId"),
                        TicketId = reader.IsDBNull("TicketId") ? null : reader.GetInt32("TicketId"),
                        ZohoTicketId = reader.IsDBNull("ZohoTicketId") ? null : reader.GetString("ZohoTicketId"),
                        Action = reader.GetString("Action"),
                        Direction = reader.GetString("Direction"),
                        Success = reader.GetBoolean("Success"),
                        RequestData = reader.IsDBNull("RequestData") ? null : reader.GetString("RequestData"),
                        ResponseData = reader.IsDBNull("ResponseData") ? null : reader.GetString("ResponseData"),
                        ErrorMessage = reader.IsDBNull("ErrorMessage") ? null : reader.GetString("ErrorMessage"),
                        HttpStatusCode = reader.IsDBNull("HttpStatusCode") ? null : reader.GetInt32("HttpStatusCode"),
                        DurationMs = reader.IsDBNull("DurationMs") ? null : reader.GetInt32("DurationMs"),
                        TriggeredByUserId = reader.IsDBNull("TriggeredByUserId") ? null : reader.GetInt32("TriggeredByUserId"),
                        TriggeredByUserName = reader.IsDBNull("TriggeredByUserName") ? null : reader.GetString("TriggeredByUserName"),
                        CreatedAt = reader.GetDateTime("CreatedAt")
                    });
                }

                // Get total count
                int totalCount = 0;
                if (await reader.NextResultAsync() && await reader.ReadAsync())
                {
                    totalCount = reader.GetInt32("TotalCount");
                }

                return (logs, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Zoho sync logs");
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
                using var command = new SqlCommand("sp_UpdateZohoTestStatus", connection)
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
                _logger.LogError(ex, $"Error updating Zoho test status for config {configId}");
                throw;
            }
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
