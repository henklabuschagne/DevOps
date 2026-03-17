namespace DevOpsTicketSystem.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string NotificationType { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
        public string Priority { get; set; } = "normal";
        public string? RelatedEntityType { get; set; }
        public int? RelatedEntityId { get; set; }
        public string? ActionUrl { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public bool IsDismissed { get; set; }
        public DateTime? DismissedAt { get; set; }
        public string DeliveryStatus { get; set; } = "pending";
        public int DeliveryAttempts { get; set; }
        public DateTime? LastDeliveryAttempt { get; set; }
        public string? ErrorMessage { get; set; }
        public string? Metadata { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class NotificationTemplate
    {
        public int TemplateId { get; set; }
        public string TemplateName { get; set; } = string.Empty;
        public string TemplateCode { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public string? Subject { get; set; }
        public string? EmailBody { get; set; }
        public string? InAppBody { get; set; }
        public string? SMSBody { get; set; }
        public bool IsActive { get; set; }
        public string Priority { get; set; } = "normal";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class NotificationRule
    {
        public int RuleId { get; set; }
        public string RuleName { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public string? Conditions { get; set; }
        public string RecipientType { get; set; } = string.Empty;
        public string? RecipientValue { get; set; }
        public string? Channels { get; set; }
        public int? TemplateId { get; set; }
        public bool IsActive { get; set; }
        public int Priority { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class UserNotificationPreference
    {
        public int PreferenceId { get; set; }
        public int UserId { get; set; }
        public string EventType { get; set; } = string.Empty;
        public bool EmailEnabled { get; set; }
        public bool InAppEnabled { get; set; }
        public bool SMSEnabled { get; set; }
        public string Frequency { get; set; } = "immediate";
        public TimeSpan? QuietHoursStart { get; set; }
        public TimeSpan? QuietHoursEnd { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class TicketWatcher
    {
        public int WatcherId { get; set; }
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public DateTime WatchedAt { get; set; }
    }

    public class NotificationQueue
    {
        public int QueueId { get; set; }
        public int NotificationId { get; set; }
        public DateTime ScheduledFor { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public string Status { get; set; } = "pending";
        public int Retries { get; set; }
        public int MaxRetries { get; set; }
    }

    public class NotificationStatistics
    {
        public int TotalNotifications { get; set; }
        public int ReadCount { get; set; }
        public int UnreadCount { get; set; }
        public int DismissedCount { get; set; }
        public int UniqueTypes { get; set; }
        public decimal? AvgReadTimeMinutes { get; set; }
        public int DeliveredCount { get; set; }
        public int FailedCount { get; set; }
    }

    public class NotificationTypeStatistics
    {
        public string NotificationType { get; set; } = string.Empty;
        public int TotalCount { get; set; }
        public int ReadCount { get; set; }
        public int DeliveredCount { get; set; }
        public decimal? AvgReadTimeMinutes { get; set; }
    }
}
