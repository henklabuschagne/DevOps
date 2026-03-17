using System.ComponentModel.DataAnnotations;

namespace DevOpsTicketSystem.DTOs
{
    // Notification Response DTO
    public class NotificationResponseDTO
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
        public string? Metadata { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // Create Notification Request
    public class CreateNotificationRequestDTO
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(int.MaxValue)]
        public string Message { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string NotificationType { get; set; } = string.Empty;

        [StringLength(20)]
        public string Channel { get; set; } = "in_app";

        [StringLength(20)]
        public string Priority { get; set; } = "normal";

        [StringLength(50)]
        public string? RelatedEntityType { get; set; }

        public int? RelatedEntityId { get; set; }

        [StringLength(500)]
        public string? ActionUrl { get; set; }

        public string? Metadata { get; set; }
    }

    // Bulk Create Notification Request
    public class BulkCreateNotificationRequestDTO
    {
        [Required]
        public List<int> UserIds { get; set; } = new();

        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(int.MaxValue)]
        public string Message { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string NotificationType { get; set; } = string.Empty;

        [StringLength(20)]
        public string Channel { get; set; } = "in_app";

        [StringLength(20)]
        public string Priority { get; set; } = "normal";

        [StringLength(50)]
        public string? RelatedEntityType { get; set; }

        public int? RelatedEntityId { get; set; }

        [StringLength(500)]
        public string? ActionUrl { get; set; }

        public string? Metadata { get; set; }
    }

    // Mark as Read Request
    public class MarkAsReadRequestDTO
    {
        [Required]
        public int NotificationId { get; set; }
    }

    // User Notification Preference DTO
    public class UserNotificationPreferenceDTO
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

    // Upsert Notification Preference Request
    public class UpsertNotificationPreferenceRequestDTO
    {
        [Required]
        [StringLength(100)]
        public string EventType { get; set; } = string.Empty;

        public bool EmailEnabled { get; set; } = true;

        public bool InAppEnabled { get; set; } = true;

        public bool SMSEnabled { get; set; } = false;

        [RegularExpression("^(immediate|hourly|daily|weekly)$")]
        public string Frequency { get; set; } = "immediate";

        public TimeSpan? QuietHoursStart { get; set; }

        public TimeSpan? QuietHoursEnd { get; set; }
    }

    // Ticket Watcher DTO
    public class TicketWatcherDTO
    {
        public int WatcherId { get; set; }
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public DateTime WatchedAt { get; set; }
    }

    // Add Ticket Watcher Request
    public class AddTicketWatcherRequestDTO
    {
        [Required]
        public int TicketId { get; set; }
    }

    // Remove Ticket Watcher Request
    public class RemoveTicketWatcherRequestDTO
    {
        [Required]
        public int TicketId { get; set; }
    }

    // Notification Statistics DTO
    public class NotificationStatisticsDTO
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

    // Notification Type Statistics DTO
    public class NotificationTypeStatisticsDTO
    {
        public string NotificationType { get; set; } = string.Empty;
        public int TotalCount { get; set; }
        public int ReadCount { get; set; }
        public int DeliveredCount { get; set; }
        public decimal? AvgReadTimeMinutes { get; set; }
    }

    // Get Notifications Query
    public class GetNotificationsQueryDTO
    {
        public bool? IsRead { get; set; }
        public string? NotificationType { get; set; }
        [Range(1, 100)]
        public int MaxResults { get; set; } = 50;
    }

    // Get Statistics Query
    public class GetNotificationStatisticsQueryDTO
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    // Unread Count Response
    public class UnreadCountResponseDTO
    {
        public int UnreadCount { get; set; }
    }
}
