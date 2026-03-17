using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DevOpsTicketSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUserRepository _userRepository;

        public NotificationsController(
            INotificationRepository notificationRepository,
            IUserRepository userRepository)
        {
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
        }

        // GET: api/notifications
        [HttpGet]
        public async Task<IActionResult> GetNotifications([FromQuery] GetNotificationsQueryDTO query)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var notifications = await _notificationRepository.GetUserNotificationsAsync(
                    currentUserId,
                    query.IsRead,
                    query.NotificationType,
                    query.MaxResults
                );

                var notificationDTOs = notifications.Select(MapToNotificationResponseDTO).ToList();

                return Ok(ApiResponse<List<NotificationResponseDTO>>.SuccessResponse(notificationDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving notifications", ex.Message));
            }
        }

        // GET: api/notifications/unread-count
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var count = await _notificationRepository.GetUnreadNotificationCountAsync(currentUserId);

                return Ok(ApiResponse<UnreadCountResponseDTO>.SuccessResponse(new UnreadCountResponseDTO { UnreadCount = count }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving unread count", ex.Message));
            }
        }

        // POST: api/notifications
        [HttpPost]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> CreateNotification([FromBody] CreateNotificationRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var notification = await _notificationRepository.CreateNotificationAsync(request);

                var notificationDTO = MapToNotificationResponseDTO(notification);

                return Ok(ApiResponse<NotificationResponseDTO>.SuccessResponse(notificationDTO, "Notification created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating notification", ex.Message));
            }
        }

        // POST: api/notifications/bulk
        [HttpPost("bulk")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> CreateBulkNotifications([FromBody] BulkCreateNotificationRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var createdNotifications = new List<NotificationResponseDTO>();

                foreach (var userId in request.UserIds)
                {
                    var createRequest = new CreateNotificationRequestDTO
                    {
                        UserId = userId,
                        Title = request.Title,
                        Message = request.Message,
                        NotificationType = request.NotificationType,
                        Channel = request.Channel,
                        Priority = request.Priority,
                        RelatedEntityType = request.RelatedEntityType,
                        RelatedEntityId = request.RelatedEntityId,
                        ActionUrl = request.ActionUrl,
                        Metadata = request.Metadata
                    };

                    var notification = await _notificationRepository.CreateNotificationAsync(createRequest);
                    createdNotifications.Add(MapToNotificationResponseDTO(notification));
                }

                return Ok(ApiResponse<List<NotificationResponseDTO>>.SuccessResponse(
                    createdNotifications, 
                    $"{createdNotifications.Count} notifications created successfully"
                ));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating bulk notifications", ex.Message));
            }
        }

        // PUT: api/notifications/{id}/read
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var success = await _notificationRepository.MarkAsReadAsync(id, currentUserId);

                if (success)
                {
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Notification marked as read"));
                }
                else
                {
                    return NotFound(ApiResponse.ErrorResponse("Notification not found or unauthorized"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error marking notification as read", ex.Message));
            }
        }

        // PUT: api/notifications/read-all
        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var count = await _notificationRepository.MarkAllAsReadAsync(currentUserId);

                return Ok(ApiResponse<object>.SuccessResponse(
                    new { UpdatedCount = count }, 
                    $"{count} notifications marked as read"
                ));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error marking all notifications as read", ex.Message));
            }
        }

        // DELETE: api/notifications/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DismissNotification(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var success = await _notificationRepository.DismissNotificationAsync(id, currentUserId);

                if (success)
                {
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Notification dismissed"));
                }
                else
                {
                    return NotFound(ApiResponse.ErrorResponse("Notification not found or unauthorized"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error dismissing notification", ex.Message));
            }
        }

        // GET: api/notifications/preferences
        [HttpGet("preferences")]
        public async Task<IActionResult> GetPreferences()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var preferences = await _notificationRepository.GetUserPreferencesAsync(currentUserId);

                var preferenceDTOs = preferences.Select(p => new UserNotificationPreferenceDTO
                {
                    PreferenceId = p.PreferenceId,
                    UserId = p.UserId,
                    EventType = p.EventType,
                    EmailEnabled = p.EmailEnabled,
                    InAppEnabled = p.InAppEnabled,
                    SMSEnabled = p.SMSEnabled,
                    Frequency = p.Frequency,
                    QuietHoursStart = p.QuietHoursStart,
                    QuietHoursEnd = p.QuietHoursEnd,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt
                }).ToList();

                return Ok(ApiResponse<List<UserNotificationPreferenceDTO>>.SuccessResponse(preferenceDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving preferences", ex.Message));
            }
        }

        // POST: api/notifications/preferences
        [HttpPost("preferences")]
        public async Task<IActionResult> UpsertPreference([FromBody] UpsertNotificationPreferenceRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var preference = await _notificationRepository.UpsertPreferenceAsync(currentUserId, request);

                var preferenceDTO = new UserNotificationPreferenceDTO
                {
                    PreferenceId = preference.PreferenceId,
                    UserId = preference.UserId,
                    EventType = preference.EventType,
                    EmailEnabled = preference.EmailEnabled,
                    InAppEnabled = preference.InAppEnabled,
                    SMSEnabled = preference.SMSEnabled,
                    Frequency = preference.Frequency,
                    QuietHoursStart = preference.QuietHoursStart,
                    QuietHoursEnd = preference.QuietHoursEnd,
                    CreatedAt = preference.CreatedAt,
                    UpdatedAt = preference.UpdatedAt
                };

                return Ok(ApiResponse<UserNotificationPreferenceDTO>.SuccessResponse(preferenceDTO, "Preference saved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error saving preference", ex.Message));
            }
        }

        // POST: api/notifications/watch
        [HttpPost("watch")]
        public async Task<IActionResult> AddTicketWatcher([FromBody] AddTicketWatcherRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var success = await _notificationRepository.AddTicketWatcherAsync(request.TicketId, currentUserId);

                if (success)
                {
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Added as watcher"));
                }
                else
                {
                    return BadRequest(ApiResponse.ErrorResponse("Already watching this ticket"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error adding watcher", ex.Message));
            }
        }

        // DELETE: api/notifications/watch/{ticketId}
        [HttpDelete("watch/{ticketId}")]
        public async Task<IActionResult> RemoveTicketWatcher(int ticketId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var success = await _notificationRepository.RemoveTicketWatcherAsync(ticketId, currentUserId);

                if (success)
                {
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Removed as watcher"));
                }
                else
                {
                    return BadRequest(ApiResponse.ErrorResponse("Not watching this ticket"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error removing watcher", ex.Message));
            }
        }

        // GET: api/notifications/watchers/{ticketId}
        [HttpGet("watchers/{ticketId}")]
        public async Task<IActionResult> GetTicketWatchers(int ticketId)
        {
            try
            {
                var watchers = await _notificationRepository.GetTicketWatchersAsync(ticketId);

                var watcherDTOs = watchers.Select(w => new TicketWatcherDTO
                {
                    WatcherId = w.WatcherId,
                    TicketId = w.TicketId,
                    UserId = w.UserId,
                    Username = w.Username,
                    FullName = w.FullName,
                    Email = w.Email,
                    WatchedAt = w.WatchedAt
                }).ToList();

                return Ok(ApiResponse<List<TicketWatcherDTO>>.SuccessResponse(watcherDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving watchers", ex.Message));
            }
        }

        // GET: api/notifications/statistics
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics([FromQuery] GetNotificationStatisticsQueryDTO query)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var statistics = await _notificationRepository.GetNotificationStatisticsAsync(
                    currentUserId,
                    query.StartDate,
                    query.EndDate
                );

                var statsDTO = new NotificationStatisticsDTO
                {
                    TotalNotifications = statistics.TotalNotifications,
                    ReadCount = statistics.ReadCount,
                    UnreadCount = statistics.UnreadCount,
                    DismissedCount = statistics.DismissedCount,
                    UniqueTypes = statistics.UniqueTypes,
                    AvgReadTimeMinutes = statistics.AvgReadTimeMinutes,
                    DeliveredCount = statistics.DeliveredCount,
                    FailedCount = statistics.FailedCount
                };

                return Ok(ApiResponse<NotificationStatisticsDTO>.SuccessResponse(statsDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving statistics", ex.Message));
            }
        }

        // GET: api/notifications/statistics/by-type
        [HttpGet("statistics/by-type")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetStatisticsByType([FromQuery] GetNotificationStatisticsQueryDTO query)
        {
            try
            {
                var statistics = await _notificationRepository.GetNotificationsByTypeAsync(
                    query.StartDate,
                    query.EndDate
                );

                var statsDTOs = statistics.Select(s => new NotificationTypeStatisticsDTO
                {
                    NotificationType = s.NotificationType,
                    TotalCount = s.TotalCount,
                    ReadCount = s.ReadCount,
                    DeliveredCount = s.DeliveredCount,
                    AvgReadTimeMinutes = s.AvgReadTimeMinutes
                }).ToList();

                return Ok(ApiResponse<List<NotificationTypeStatisticsDTO>>.SuccessResponse(statsDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving statistics", ex.Message));
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        private NotificationResponseDTO MapToNotificationResponseDTO(Models.Notification notification)
        {
            return new NotificationResponseDTO
            {
                NotificationId = notification.NotificationId,
                UserId = notification.UserId,
                Title = notification.Title,
                Message = notification.Message,
                NotificationType = notification.NotificationType,
                Channel = notification.Channel,
                Priority = notification.Priority,
                RelatedEntityType = notification.RelatedEntityType,
                RelatedEntityId = notification.RelatedEntityId,
                ActionUrl = notification.ActionUrl,
                IsRead = notification.IsRead,
                ReadAt = notification.ReadAt,
                IsDismissed = notification.IsDismissed,
                DismissedAt = notification.DismissedAt,
                DeliveryStatus = notification.DeliveryStatus,
                Metadata = notification.Metadata,
                CreatedAt = notification.CreatedAt
            };
        }
    }
}
