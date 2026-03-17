using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface INotificationRepository
    {
        // Notifications
        Task<List<Notification>> GetUserNotificationsAsync(int userId, bool? isRead = null, string? notificationType = null, int maxResults = 50);
        Task<int> GetUnreadNotificationCountAsync(int userId);
        Task<Notification> CreateNotificationAsync(CreateNotificationRequestDTO request);
        Task<bool> MarkAsReadAsync(int notificationId, int userId);
        Task<int> MarkAllAsReadAsync(int userId);
        Task<bool> DismissNotificationAsync(int notificationId, int userId);
        Task UpdateDeliveryStatusAsync(int notificationId, string deliveryStatus, string? errorMessage = null);
        
        // Preferences
        Task<List<UserNotificationPreference>> GetUserPreferencesAsync(int userId);
        Task<UserNotificationPreference> UpsertPreferenceAsync(int userId, UpsertNotificationPreferenceRequestDTO request);
        
        // Watchers
        Task<bool> AddTicketWatcherAsync(int ticketId, int userId);
        Task<bool> RemoveTicketWatcherAsync(int ticketId, int userId);
        Task<List<TicketWatcher>> GetTicketWatchersAsync(int ticketId);
        
        // Statistics
        Task<NotificationStatistics> GetNotificationStatisticsAsync(int? userId = null, DateTime? startDate = null, DateTime? endDate = null);
        Task<List<NotificationTypeStatistics>> GetNotificationsByTypeAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}
