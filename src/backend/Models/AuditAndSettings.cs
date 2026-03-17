namespace DevOpsTicketSystem.Models
{
    public class AuditLog
    {
        public int LogId { get; set; }
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public int? EntityId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? Changes { get; set; }
        public string? IPAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SystemSetting
    {
        public int SettingId { get; set; }
        public string SettingKey { get; set; } = string.Empty;
        public string? SettingValue { get; set; }
        public string SettingType { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? Description { get; set; }
        public bool IsEditable { get; set; }
        public int? UpdatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class FileAttachment
    {
        public int AttachmentId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? FileType { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string? FileUrl { get; set; }
        public string EntityType { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public int UploadedByUserId { get; set; }
        public string? UploadedByUsername { get; set; }
        public string? UploadedByFullName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Activity
    {
        public int ActivityId { get; set; }
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string ActivityType { get; set; } = string.Empty;
        public string ActivityText { get; set; } = string.Empty;
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
        public string? Metadata { get; set; }
        public bool IsPublic { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Tag
    {
        public int TagId { get; set; }
        public string TagName { get; set; } = string.Empty;
        public string? TagColor { get; set; }
        public string? Category { get; set; }
        public int UsageCount { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TicketTag
    {
        public int TagId { get; set; }
        public string TagName { get; set; } = string.Empty;
        public string? TagColor { get; set; }
        public string? Category { get; set; }
        public int? AddedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
