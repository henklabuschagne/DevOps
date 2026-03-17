using System.ComponentModel.DataAnnotations;

namespace DevOpsTicketSystem.DTOs
{
    // Audit Log DTOs
    public class AuditLogDTO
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

    public class CreateAuditLogRequestDTO
    {
        [Required]
        [StringLength(100)]
        public string Action { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string EntityType { get; set; } = string.Empty;

        public int? EntityId { get; set; }

        public string? OldValue { get; set; }

        public string? NewValue { get; set; }

        public string? Changes { get; set; }

        [StringLength(50)]
        public string? IPAddress { get; set; }

        [StringLength(500)]
        public string? UserAgent { get; set; }
    }

    public class GetAuditLogsQueryDTO
    {
        public int? UserId { get; set; }
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
        public string? Action { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        [Range(1, 1000)]
        public int MaxResults { get; set; } = 100;
    }

    // System Settings DTOs
    public class SystemSettingDTO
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

    public class UpsertSystemSettingRequestDTO
    {
        [Required]
        [StringLength(200)]
        public string SettingKey { get; set; } = string.Empty;

        public string? SettingValue { get; set; }

        [Required]
        [RegularExpression("^(string|number|boolean|json)$")]
        public string SettingType { get; set; } = "string";

        [StringLength(100)]
        public string? Category { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsEditable { get; set; } = true;
    }

    // File Attachment DTOs
    public class FileAttachmentDTO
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

    public class CreateFileAttachmentRequestDTO
    {
        [Required]
        [StringLength(500)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [Range(1, long.MaxValue)]
        public long FileSize { get; set; }

        [StringLength(100)]
        public string? FileType { get; set; }

        [Required]
        [StringLength(1000)]
        public string FilePath { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? FileUrl { get; set; }

        [Required]
        [StringLength(100)]
        public string EntityType { get; set; } = string.Empty;

        [Required]
        public int EntityId { get; set; }
    }

    // Activity Feed DTOs
    public class ActivityDTO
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

    public class CreateActivityRequestDTO
    {
        [Required]
        [StringLength(100)]
        public string ActivityType { get; set; } = string.Empty;

        [Required]
        public string ActivityText { get; set; } = string.Empty;

        [StringLength(100)]
        public string? EntityType { get; set; }

        public int? EntityId { get; set; }

        public string? Metadata { get; set; }

        public bool IsPublic { get; set; } = true;
    }

    public class GetActivityFeedQueryDTO
    {
        public int? UserId { get; set; }
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
        [Range(1, 200)]
        public int MaxResults { get; set; } = 50;
    }

    // Tag DTOs
    public class TagDTO
    {
        public int TagId { get; set; }
        public string TagName { get; set; } = string.Empty;
        public string? TagColor { get; set; }
        public string? Category { get; set; }
        public int UsageCount { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateTagRequestDTO
    {
        [Required]
        [StringLength(100)]
        public string TagName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? TagColor { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }
    }

    public class TicketTagDTO
    {
        public int TagId { get; set; }
        public string TagName { get; set; } = string.Empty;
        public string? TagColor { get; set; }
        public string? Category { get; set; }
        public int? AddedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AddTagToTicketRequestDTO
    {
        [Required]
        public int TicketId { get; set; }

        [Required]
        public int TagId { get; set; }
    }
}
