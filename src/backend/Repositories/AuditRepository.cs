using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class AuditRepository : IAuditRepository
    {
        private readonly string _connectionString;

        public AuditRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Audit Logs
        public async Task<int> CreateAuditLogAsync(int userId, CreateAuditLogRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var logId = await connection.QueryFirstOrDefaultAsync<int>(
                "sp_CreateAuditLog",
                new 
                {
                    UserId = userId,
                    Action = request.Action,
                    EntityType = request.EntityType,
                    EntityId = request.EntityId,
                    OldValue = request.OldValue,
                    NewValue = request.NewValue,
                    Changes = request.Changes,
                    IPAddress = request.IPAddress,
                    UserAgent = request.UserAgent
                },
                commandType: CommandType.StoredProcedure
            );

            return logId;
        }

        public async Task<List<AuditLog>> GetAuditLogsAsync(GetAuditLogsQueryDTO query)
        {
            using var connection = CreateConnection();
            
            var logs = await connection.QueryAsync<AuditLog>(
                "sp_GetAuditLogs",
                new 
                {
                    UserId = query.UserId,
                    EntityType = query.EntityType,
                    EntityId = query.EntityId,
                    Action = query.Action,
                    StartDate = query.StartDate,
                    EndDate = query.EndDate,
                    MaxResults = query.MaxResults
                },
                commandType: CommandType.StoredProcedure
            );

            return logs.ToList();
        }

        public async Task<List<AuditLog>> GetEntityAuditTrailAsync(string entityType, int entityId)
        {
            using var connection = CreateConnection();
            
            var logs = await connection.QueryAsync<AuditLog>(
                "sp_GetEntityAuditTrail",
                new { EntityType = entityType, EntityId = entityId },
                commandType: CommandType.StoredProcedure
            );

            return logs.ToList();
        }

        // System Settings
        public async Task<List<SystemSetting>> GetSystemSettingsAsync(string? category = null)
        {
            using var connection = CreateConnection();
            
            var settings = await connection.QueryAsync<SystemSetting>(
                "sp_GetSystemSettings",
                new { Category = category },
                commandType: CommandType.StoredProcedure
            );

            return settings.ToList();
        }

        public async Task<SystemSetting?> GetSettingByKeyAsync(string settingKey)
        {
            using var connection = CreateConnection();
            
            var setting = await connection.QueryFirstOrDefaultAsync<SystemSetting>(
                "sp_GetSettingByKey",
                new { SettingKey = settingKey },
                commandType: CommandType.StoredProcedure
            );

            return setting;
        }

        public async Task<SystemSetting> UpsertSystemSettingAsync(int userId, UpsertSystemSettingRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var setting = await connection.QueryFirstOrDefaultAsync<SystemSetting>(
                "sp_UpsertSystemSetting",
                new 
                {
                    SettingKey = request.SettingKey,
                    SettingValue = request.SettingValue,
                    SettingType = request.SettingType,
                    Category = request.Category,
                    Description = request.Description,
                    IsEditable = request.IsEditable,
                    UpdatedByUserId = userId
                },
                commandType: CommandType.StoredProcedure
            );

            return setting ?? throw new Exception("Failed to upsert setting");
        }

        // File Attachments
        public async Task<FileAttachment> CreateFileAttachmentAsync(int userId, CreateFileAttachmentRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var attachment = await connection.QueryFirstOrDefaultAsync<FileAttachment>(
                "sp_CreateFileAttachment",
                new 
                {
                    FileName = request.FileName,
                    FileSize = request.FileSize,
                    FileType = request.FileType,
                    FilePath = request.FilePath,
                    FileUrl = request.FileUrl,
                    EntityType = request.EntityType,
                    EntityId = request.EntityId,
                    UploadedByUserId = userId
                },
                commandType: CommandType.StoredProcedure
            );

            return attachment ?? throw new Exception("Failed to create attachment");
        }

        public async Task<List<FileAttachment>> GetFileAttachmentsAsync(string entityType, int entityId)
        {
            using var connection = CreateConnection();
            
            var attachments = await connection.QueryAsync<FileAttachment>(
                "sp_GetFileAttachments",
                new { EntityType = entityType, EntityId = entityId },
                commandType: CommandType.StoredProcedure
            );

            return attachments.ToList();
        }

        public async Task<bool> DeleteFileAttachmentAsync(int attachmentId, int userId)
        {
            using var connection = CreateConnection();
            
            try
            {
                await connection.ExecuteAsync(
                    "sp_DeleteFileAttachment",
                    new { AttachmentId = attachmentId, UserId = userId },
                    commandType: CommandType.StoredProcedure
                );
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Activity Feed
        public async Task<int> CreateActivityAsync(int userId, CreateActivityRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var activityId = await connection.QueryFirstOrDefaultAsync<int>(
                "sp_CreateActivity",
                new 
                {
                    UserId = userId,
                    ActivityType = request.ActivityType,
                    ActivityText = request.ActivityText,
                    EntityType = request.EntityType,
                    EntityId = request.EntityId,
                    Metadata = request.Metadata,
                    IsPublic = request.IsPublic
                },
                commandType: CommandType.StoredProcedure
            );

            return activityId;
        }

        public async Task<List<Activity>> GetActivityFeedAsync(GetActivityFeedQueryDTO query)
        {
            using var connection = CreateConnection();
            
            var activities = await connection.QueryAsync<Activity>(
                "sp_GetActivityFeed",
                new 
                {
                    UserId = query.UserId,
                    EntityType = query.EntityType,
                    EntityId = query.EntityId,
                    MaxResults = query.MaxResults
                },
                commandType: CommandType.StoredProcedure
            );

            return activities.ToList();
        }

        // Tags
        public async Task<List<Tag>> GetAllTagsAsync(string? category = null)
        {
            using var connection = CreateConnection();
            
            var tags = await connection.QueryAsync<Tag>(
                "sp_GetAllTags",
                new { Category = category },
                commandType: CommandType.StoredProcedure
            );

            return tags.ToList();
        }

        public async Task<Tag> CreateTagAsync(int userId, CreateTagRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var tag = await connection.QueryFirstOrDefaultAsync<Tag>(
                "sp_CreateTag",
                new 
                {
                    TagName = request.TagName,
                    TagColor = request.TagColor,
                    Category = request.Category,
                    CreatedByUserId = userId
                },
                commandType: CommandType.StoredProcedure
            );

            return tag ?? throw new Exception("Failed to create tag");
        }

        public async Task<bool> AddTagToTicketAsync(int ticketId, int tagId, int userId)
        {
            using var connection = CreateConnection();
            
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_AddTagToTicket",
                new { TicketId = ticketId, TagId = tagId, AddedByUserId = userId },
                commandType: CommandType.StoredProcedure
            );

            return result?.Success == 1;
        }

        public async Task<bool> RemoveTagFromTicketAsync(int ticketId, int tagId)
        {
            using var connection = CreateConnection();
            
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_RemoveTagFromTicket",
                new { TicketId = ticketId, TagId = tagId },
                commandType: CommandType.StoredProcedure
            );

            return result?.Success == 1;
        }

        public async Task<List<TicketTag>> GetTicketTagsAsync(int ticketId)
        {
            using var connection = CreateConnection();
            
            var tags = await connection.QueryAsync<TicketTag>(
                "sp_GetTicketTags",
                new { TicketId = ticketId },
                commandType: CommandType.StoredProcedure
            );

            return tags.ToList();
        }
    }
}
