using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface IAuditRepository
    {
        // Audit Logs
        Task<int> CreateAuditLogAsync(int userId, CreateAuditLogRequestDTO request);
        Task<List<AuditLog>> GetAuditLogsAsync(GetAuditLogsQueryDTO query);
        Task<List<AuditLog>> GetEntityAuditTrailAsync(string entityType, int entityId);
        
        // System Settings
        Task<List<SystemSetting>> GetSystemSettingsAsync(string? category = null);
        Task<SystemSetting?> GetSettingByKeyAsync(string settingKey);
        Task<SystemSetting> UpsertSystemSettingAsync(int userId, UpsertSystemSettingRequestDTO request);
        
        // File Attachments
        Task<FileAttachment> CreateFileAttachmentAsync(int userId, CreateFileAttachmentRequestDTO request);
        Task<List<FileAttachment>> GetFileAttachmentsAsync(string entityType, int entityId);
        Task<bool> DeleteFileAttachmentAsync(int attachmentId, int userId);
        
        // Activity Feed
        Task<int> CreateActivityAsync(int userId, CreateActivityRequestDTO request);
        Task<List<Activity>> GetActivityFeedAsync(GetActivityFeedQueryDTO query);
        
        // Tags
        Task<List<Tag>> GetAllTagsAsync(string? category = null);
        Task<Tag> CreateTagAsync(int userId, CreateTagRequestDTO request);
        Task<bool> AddTagToTicketAsync(int ticketId, int tagId, int userId);
        Task<bool> RemoveTagFromTicketAsync(int ticketId, int tagId);
        Task<List<TicketTag>> GetTicketTagsAsync(int ticketId);
    }
}
