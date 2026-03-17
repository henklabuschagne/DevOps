using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly string _connectionString;

        public NotificationRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(int userId, bool? isRead = null, string? notificationType = null, int maxResults = 50)
        {
            using var connection = CreateConnection();
            var notifications = await connection.QueryAsync<Notification>(
                "sp_GetUserNotifications",
                new 
                { 
                    UserId = userId, 
                    IsRead = isRead, 
                    NotificationType = notificationType,
                    MaxResults = maxResults
                },
                commandType: CommandType.StoredProcedure
            );

            return notifications.ToList();
        }

        public async Task<int> GetUnreadNotificationCountAsync(int userId)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<int>(
                "sp_GetUnreadNotificationCount",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<Notification> CreateNotificationAsync(CreateNotificationRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@Title", request.Title);
            parameters.Add("@Message", request.Message);
            parameters.Add("@NotificationType", request.NotificationType);
            parameters.Add("@Channel", request.Channel);
            parameters.Add("@Priority", request.Priority);
            parameters.Add("@RelatedEntityType", request.RelatedEntityType);
            parameters.Add("@RelatedEntityId", request.RelatedEntityId);
            parameters.Add("@ActionUrl", request.ActionUrl);
            parameters.Add("@Metadata", request.Metadata);
            parameters.Add("@NotificationId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var notification = await connection.QueryFirstOrDefaultAsync<Notification>(
                "sp_CreateNotification",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return notification ?? throw new Exception("Failed to create notification");
        }

        public async Task<bool> MarkAsReadAsync(int notificationId, int userId)
        {
            using var connection = CreateConnection();
            
            try
            {
                await connection.ExecuteAsync(
                    "sp_MarkNotificationAsRead",
                    new { NotificationId = notificationId, UserId = userId },
                    commandType: CommandType.StoredProcedure
                );
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> MarkAllAsReadAsync(int userId)
        {
            using var connection = CreateConnection();
            
            var result = await connection.QueryFirstOrDefaultAsync<int>(
                "sp_MarkAllNotificationsAsRead",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<bool> DismissNotificationAsync(int notificationId, int userId)
        {
            using var connection = CreateConnection();
            
            try
            {
                await connection.ExecuteAsync(
                    "sp_DismissNotification",
                    new { NotificationId = notificationId, UserId = userId },
                    commandType: CommandType.StoredProcedure
                );
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task UpdateDeliveryStatusAsync(int notificationId, string deliveryStatus, string? errorMessage = null)
        {
            using var connection = CreateConnection();
            
            await connection.ExecuteAsync(
                "sp_UpdateNotificationDeliveryStatus",
                new 
                { 
                    NotificationId = notificationId, 
                    DeliveryStatus = deliveryStatus,
                    ErrorMessage = errorMessage
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<List<UserNotificationPreference>> GetUserPreferencesAsync(int userId)
        {
            using var connection = CreateConnection();
            var preferences = await connection.QueryAsync<UserNotificationPreference>(
                "sp_GetUserNotificationPreferences",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );

            return preferences.ToList();
        }

        public async Task<UserNotificationPreference> UpsertPreferenceAsync(int userId, UpsertNotificationPreferenceRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new
            {
                UserId = userId,
                EventType = request.EventType,
                EmailEnabled = request.EmailEnabled,
                InAppEnabled = request.InAppEnabled,
                SMSEnabled = request.SMSEnabled,
                Frequency = request.Frequency,
                QuietHoursStart = request.QuietHoursStart,
                QuietHoursEnd = request.QuietHoursEnd
            };

            var preference = await connection.QueryFirstOrDefaultAsync<UserNotificationPreference>(
                "sp_UpsertNotificationPreference",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return preference ?? throw new Exception("Failed to upsert preference");
        }

        public async Task<bool> AddTicketWatcherAsync(int ticketId, int userId)
        {
            using var connection = CreateConnection();
            
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_AddTicketWatcher",
                new { TicketId = ticketId, UserId = userId },
                commandType: CommandType.StoredProcedure
            );

            return result?.Success == 1;
        }

        public async Task<bool> RemoveTicketWatcherAsync(int ticketId, int userId)
        {
            using var connection = CreateConnection();
            
            var result = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "sp_RemoveTicketWatcher",
                new { TicketId = ticketId, UserId = userId },
                commandType: CommandType.StoredProcedure
            );

            return result?.Success == 1;
        }

        public async Task<List<TicketWatcher>> GetTicketWatchersAsync(int ticketId)
        {
            using var connection = CreateConnection();
            var watchers = await connection.QueryAsync<TicketWatcher>(
                "sp_GetTicketWatchers",
                new { TicketId = ticketId },
                commandType: CommandType.StoredProcedure
            );

            return watchers.ToList();
        }

        public async Task<NotificationStatistics> GetNotificationStatisticsAsync(int? userId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = CreateConnection();
            var statistics = await connection.QueryFirstOrDefaultAsync<NotificationStatistics>(
                "sp_GetNotificationStatistics",
                new { UserId = userId, StartDate = startDate, EndDate = endDate },
                commandType: CommandType.StoredProcedure
            );

            return statistics ?? new NotificationStatistics();
        }

        public async Task<List<NotificationTypeStatistics>> GetNotificationsByTypeAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = CreateConnection();
            var statistics = await connection.QueryAsync<NotificationTypeStatistics>(
                "sp_GetNotificationsByType",
                new { StartDate = startDate, EndDate = endDate },
                commandType: CommandType.StoredProcedure
            );

            return statistics.ToList();
        }
    }
}
