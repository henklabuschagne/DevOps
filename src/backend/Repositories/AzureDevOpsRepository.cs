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
    public interface IAzureDevOpsRepository
    {
        Task<AzureDevOpsConfigDto> GetConfigAsync();
        Task<AzureDevOpsConfigDto> UpsertConfigAsync(UpsertAzureDevOpsConfigRequest request, int userId);
        Task<AzureDevOpsWorkItemLinkDto> CreateWorkItemLinkAsync(int ticketId, string workItemId, string workItemType, string workItemUrl);
        Task<AzureDevOpsWorkItemLinkDto> GetWorkItemLinkAsync(int ticketId);
        Task UpdateWorkItemLinkStatusAsync(int ticketId, string syncStatus, string syncError = null);
        Task<int> LogSyncAsync(LogAzureDevOpsSyncRequest request, int? userId = null);
        Task<(List<AzureDevOpsSyncLogDto> Logs, int TotalCount)> GetSyncLogsAsync(int? ticketId, int pageNumber, int pageSize);
        Task UpdateTestStatusAsync(int configId, bool success, string message);
    }

    public class AzureDevOpsRepository : IAzureDevOpsRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<AzureDevOpsRepository> _logger;

        public AzureDevOpsRepository(IConfiguration configuration, ILogger<AzureDevOpsRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        /// <summary>
        /// Get active Azure DevOps configuration
        /// </summary>
        public async Task<AzureDevOpsConfigDto> GetConfigAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAzureDevOpsConfig", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new AzureDevOpsConfigDto
                    {
                        ConfigId = reader.GetInt32("ConfigId"),
                        Name = reader.GetString("Name"),
                        IsEnabled = reader.GetBoolean("IsEnabled"),
                        Organization = reader.GetString("Organization"),
                        Project = reader.GetString("Project"),
                        PersonalAccessToken = reader.GetString("PersonalAccessToken"),
                        WorkItemType = reader.GetString("WorkItemType"),
                        AreaPath = reader.IsDBNull("AreaPath") ? null : reader.GetString("AreaPath"),
                        IterationPath = reader.IsDBNull("IterationPath") ? null : reader.GetString("IterationPath"),
                        DefaultAssignedTo = reader.IsDBNull("DefaultAssignedTo") ? null : reader.GetString("DefaultAssignedTo"),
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
                _logger.LogError(ex, "Error getting Azure DevOps config");
                throw;
            }
        }

        /// <summary>
        /// Create or update Azure DevOps configuration
        /// </summary>
        public async Task<AzureDevOpsConfigDto> UpsertConfigAsync(UpsertAzureDevOpsConfigRequest request, int userId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UpsertAzureDevOpsConfig", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@ConfigId", (object)request.ConfigId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Name", request.Name);
                command.Parameters.AddWithValue("@IsEnabled", request.IsEnabled);
                command.Parameters.AddWithValue("@Organization", request.Organization);
                command.Parameters.AddWithValue("@Project", request.Project);
                command.Parameters.AddWithValue("@PersonalAccessToken", request.PersonalAccessToken);
                command.Parameters.AddWithValue("@WorkItemType", request.WorkItemType ?? "Task");
                command.Parameters.AddWithValue("@AreaPath", (object)request.AreaPath ?? DBNull.Value);
                command.Parameters.AddWithValue("@IterationPath", (object)request.IterationPath ?? DBNull.Value);
                command.Parameters.AddWithValue("@DefaultAssignedTo", (object)request.DefaultAssignedTo ?? DBNull.Value);
                command.Parameters.AddWithValue("@CustomFieldMappings", 
                    request.CustomFieldMappings != null 
                        ? JsonSerializer.Serialize(request.CustomFieldMappings) 
                        : DBNull.Value);
                command.Parameters.AddWithValue("@UserId", userId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new AzureDevOpsConfigDto
                    {
                        ConfigId = reader.GetInt32("ConfigId"),
                        Name = reader.GetString("Name"),
                        IsEnabled = reader.GetBoolean("IsEnabled"),
                        Organization = reader.GetString("Organization"),
                        Project = reader.GetString("Project"),
                        PersonalAccessToken = reader.GetString("PersonalAccessToken"),
                        WorkItemType = reader.GetString("WorkItemType"),
                        AreaPath = reader.IsDBNull("AreaPath") ? null : reader.GetString("AreaPath"),
                        IterationPath = reader.IsDBNull("IterationPath") ? null : reader.GetString("IterationPath"),
                        DefaultAssignedTo = reader.IsDBNull("DefaultAssignedTo") ? null : reader.GetString("DefaultAssignedTo"),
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

                throw new Exception("Failed to upsert Azure DevOps config");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting Azure DevOps config");
                throw;
            }
        }

        /// <summary>
        /// Create a link between internal ticket and Azure DevOps work item
        /// </summary>
        public async Task<AzureDevOpsWorkItemLinkDto> CreateWorkItemLinkAsync(
            int ticketId,
            string workItemId,
            string workItemType,
            string workItemUrl)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_CreateAzureDevOpsWorkItemLink", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TicketId", ticketId);
                command.Parameters.AddWithValue("@WorkItemId", workItemId);
                command.Parameters.AddWithValue("@WorkItemType", workItemType);
                command.Parameters.AddWithValue("@WorkItemUrl", (object)workItemUrl ?? DBNull.Value);
                command.Parameters.AddWithValue("@SyncStatus", "synced");

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new AzureDevOpsWorkItemLinkDto
                    {
                        LinkId = reader.GetInt32("LinkId"),
                        TicketId = reader.GetInt32("TicketId"),
                        WorkItemId = reader.GetString("WorkItemId"),
                        WorkItemType = reader.GetString("WorkItemType"),
                        WorkItemUrl = reader.IsDBNull("WorkItemUrl") ? null : reader.GetString("WorkItemUrl"),
                        SyncStatus = reader.GetString("SyncStatus"),
                        SyncDirection = reader.GetString("SyncDirection"),
                        LastSyncedAt = reader.IsDBNull("LastSyncedAt") ? null : reader.GetDateTime("LastSyncedAt"),
                        SyncError = reader.IsDBNull("SyncError") ? null : reader.GetString("SyncError"),
                        SyncAttempts = reader.GetInt32("SyncAttempts"),
                        CreatedAt = reader.GetDateTime("CreatedAt"),
                        UpdatedAt = reader.GetDateTime("UpdatedAt")
                    };
                }

                throw new Exception("Failed to create Azure DevOps work item link");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating work item link for ticket {ticketId}");
                throw;
            }
        }

        /// <summary>
        /// Get work item link by ticket ID
        /// </summary>
        public async Task<AzureDevOpsWorkItemLinkDto> GetWorkItemLinkAsync(int ticketId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetAzureDevOpsWorkItemLink", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TicketId", ticketId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new AzureDevOpsWorkItemLinkDto
                    {
                        LinkId = reader.GetInt32("LinkId"),
                        TicketId = reader.GetInt32("TicketId"),
                        WorkItemId = reader.GetString("WorkItemId"),
                        WorkItemType = reader.GetString("WorkItemType"),
                        WorkItemUrl = reader.IsDBNull("WorkItemUrl") ? null : reader.GetString("WorkItemUrl"),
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
                _logger.LogError(ex, $"Error getting work item link for ticket {ticketId}");
                throw;
            }
        }

        /// <summary>
        /// Update sync status of a work item link
        /// </summary>
        public async Task UpdateWorkItemLinkStatusAsync(int ticketId, string syncStatus, string syncError = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UpdateAzureDevOpsLinkStatus", connection)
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
                _logger.LogError(ex, $"Error updating work item link status for ticket {ticketId}");
                throw;
            }
        }

        /// <summary>
        /// Log a sync operation
        /// </summary>
        public async Task<int> LogSyncAsync(LogAzureDevOpsSyncRequest request, int? userId = null)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_LogAzureDevOpsSync", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.AddWithValue("@TicketId", (object)request.TicketId ?? DBNull.Value);
                command.Parameters.AddWithValue("@WorkItemId", (object)request.WorkItemId ?? DBNull.Value);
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
                _logger.LogError(ex, "Error logging Azure DevOps sync");
                throw;
            }
        }

        /// <summary>
        /// Get sync logs with pagination
        /// </summary>
        public async Task<(List<AzureDevOpsSyncLogDto> Logs, int TotalCount)> GetSyncLogsAsync(
            int? ticketId,
            int pageNumber,
            int pageSize)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                
                // Build dynamic query since we don't have a stored procedure for this yet
                var query = @"
                    SELECT 
                        zsl.SyncLogId,
                        zsl.TicketId,
                        zsl.WorkItemId,
                        zsl.Action,
                        zsl.Direction,
                        zsl.Success,
                        zsl.RequestData,
                        zsl.ResponseData,
                        zsl.ErrorMessage,
                        zsl.HttpStatusCode,
                        zsl.DurationMs,
                        zsl.TriggeredByUserId,
                        u.FullName AS TriggeredByUserName,
                        zsl.CreatedAt
                    FROM AzureDevOpsSyncLog zsl
                    LEFT JOIN Users u ON zsl.TriggeredByUserId = u.UserId
                    WHERE (@TicketId IS NULL OR zsl.TicketId = @TicketId)
                    ORDER BY zsl.CreatedAt DESC
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY;

                    SELECT COUNT(*) 
                    FROM AzureDevOpsSyncLog
                    WHERE (@TicketId IS NULL OR TicketId = @TicketId);
                ";

                using var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TicketId", (object)ticketId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var logs = new List<AzureDevOpsSyncLogDto>();
                while (await reader.ReadAsync())
                {
                    logs.Add(new AzureDevOpsSyncLogDto
                    {
                        SyncLogId = reader.GetInt32(reader.GetOrdinal("SyncLogId")),
                        TicketId = reader.IsDBNull(reader.GetOrdinal("TicketId")) ? null : reader.GetInt32(reader.GetOrdinal("TicketId")),
                        WorkItemId = reader.IsDBNull(reader.GetOrdinal("WorkItemId")) ? null : reader.GetString(reader.GetOrdinal("WorkItemId")),
                        Action = reader.GetString(reader.GetOrdinal("Action")),
                        Direction = reader.GetString(reader.GetOrdinal("Direction")),
                        Success = reader.GetBoolean(reader.GetOrdinal("Success")),
                        RequestData = reader.IsDBNull(reader.GetOrdinal("RequestData")) ? null : reader.GetString(reader.GetOrdinal("RequestData")),
                        ResponseData = reader.IsDBNull(reader.GetOrdinal("ResponseData")) ? null : reader.GetString(reader.GetOrdinal("ResponseData")),
                        ErrorMessage = reader.IsDBNull(reader.GetOrdinal("ErrorMessage")) ? null : reader.GetString(reader.GetOrdinal("ErrorMessage")),
                        HttpStatusCode = reader.IsDBNull(reader.GetOrdinal("HttpStatusCode")) ? null : reader.GetInt32(reader.GetOrdinal("HttpStatusCode")),
                        DurationMs = reader.IsDBNull(reader.GetOrdinal("DurationMs")) ? null : reader.GetInt32(reader.GetOrdinal("DurationMs")),
                        TriggeredByUserId = reader.IsDBNull(reader.GetOrdinal("TriggeredByUserId")) ? null : reader.GetInt32(reader.GetOrdinal("TriggeredByUserId")),
                        TriggeredByUserName = reader.IsDBNull(reader.GetOrdinal("TriggeredByUserName")) ? null : reader.GetString(reader.GetOrdinal("TriggeredByUserName")),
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
                _logger.LogError(ex, "Error getting Azure DevOps sync logs");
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
                using var command = new SqlCommand("sp_UpdateAzureDevOpsTestStatus", connection)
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
