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
    public class AuditController : ControllerBase
    {
        private readonly IAuditRepository _auditRepository;

        public AuditController(IAuditRepository auditRepository)
        {
            _auditRepository = auditRepository;
        }

        // ===== AUDIT LOGS =====

        // GET: api/audit/logs
        [HttpGet("logs")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAuditLogs([FromQuery] GetAuditLogsQueryDTO query)
        {
            try
            {
                var logs = await _auditRepository.GetAuditLogsAsync(query);

                var dtos = logs.Select(l => new AuditLogDTO
                {
                    LogId = l.LogId,
                    UserId = l.UserId,
                    Username = l.Username,
                    FullName = l.FullName,
                    Action = l.Action,
                    EntityType = l.EntityType,
                    EntityId = l.EntityId,
                    OldValue = l.OldValue,
                    NewValue = l.NewValue,
                    Changes = l.Changes,
                    IPAddress = l.IPAddress,
                    UserAgent = l.UserAgent,
                    CreatedAt = l.CreatedAt
                }).ToList();

                return Ok(ApiResponse<List<AuditLogDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving audit logs", ex.Message));
            }
        }

        // GET: api/audit/trail/{entityType}/{entityId}
        [HttpGet("trail/{entityType}/{entityId}")]
        public async Task<IActionResult> GetEntityAuditTrail(string entityType, int entityId)
        {
            try
            {
                var logs = await _auditRepository.GetEntityAuditTrailAsync(entityType, entityId);

                var dtos = logs.Select(l => new AuditLogDTO
                {
                    LogId = l.LogId,
                    UserId = l.UserId,
                    Username = l.Username,
                    FullName = l.FullName,
                    Action = l.Action,
                    EntityType = l.EntityType,
                    EntityId = l.EntityId,
                    OldValue = l.OldValue,
                    NewValue = l.NewValue,
                    Changes = l.Changes,
                    IPAddress = l.IPAddress,
                    UserAgent = l.UserAgent,
                    CreatedAt = l.CreatedAt
                }).ToList();

                return Ok(ApiResponse<List<AuditLogDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving audit trail", ex.Message));
            }
        }

        // POST: api/audit/logs
        [HttpPost("logs")]
        public async Task<IActionResult> CreateAuditLog([FromBody] CreateAuditLogRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var logId = await _auditRepository.CreateAuditLogAsync(currentUserId, request);

                return Ok(ApiResponse<object>.SuccessResponse(new { LogId = logId }, "Audit log created"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating audit log", ex.Message));
            }
        }

        // ===== SYSTEM SETTINGS =====

        // GET: api/audit/settings
        [HttpGet("settings")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetSystemSettings([FromQuery] string? category = null)
        {
            try
            {
                var settings = await _auditRepository.GetSystemSettingsAsync(category);

                var dtos = settings.Select(s => new SystemSettingDTO
                {
                    SettingId = s.SettingId,
                    SettingKey = s.SettingKey,
                    SettingValue = s.SettingValue,
                    SettingType = s.SettingType,
                    Category = s.Category,
                    Description = s.Description,
                    IsEditable = s.IsEditable,
                    UpdatedByUserId = s.UpdatedByUserId,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                }).ToList();

                return Ok(ApiResponse<List<SystemSettingDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving settings", ex.Message));
            }
        }

        // GET: api/audit/settings/{key}
        [HttpGet("settings/{key}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetSettingByKey(string key)
        {
            try
            {
                var setting = await _auditRepository.GetSettingByKeyAsync(key);

                if (setting == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Setting not found"));
                }

                var dto = new SystemSettingDTO
                {
                    SettingId = setting.SettingId,
                    SettingKey = setting.SettingKey,
                    SettingValue = setting.SettingValue,
                    SettingType = setting.SettingType,
                    Category = setting.Category,
                    Description = setting.Description,
                    IsEditable = setting.IsEditable,
                    UpdatedByUserId = setting.UpdatedByUserId,
                    CreatedAt = setting.CreatedAt,
                    UpdatedAt = setting.UpdatedAt
                };

                return Ok(ApiResponse<SystemSettingDTO>.SuccessResponse(dto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving setting", ex.Message));
            }
        }

        // POST: api/audit/settings
        [HttpPost("settings")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpsertSystemSetting([FromBody] UpsertSystemSettingRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var setting = await _auditRepository.UpsertSystemSettingAsync(currentUserId, request);

                var dto = new SystemSettingDTO
                {
                    SettingId = setting.SettingId,
                    SettingKey = setting.SettingKey,
                    SettingValue = setting.SettingValue,
                    SettingType = setting.SettingType,
                    Category = setting.Category,
                    Description = setting.Description,
                    IsEditable = setting.IsEditable,
                    UpdatedByUserId = setting.UpdatedByUserId,
                    CreatedAt = setting.CreatedAt,
                    UpdatedAt = setting.UpdatedAt
                };

                return Ok(ApiResponse<SystemSettingDTO>.SuccessResponse(dto, "Setting saved successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error saving setting", ex.Message));
            }
        }

        // ===== FILE ATTACHMENTS =====

        // GET: api/audit/attachments/{entityType}/{entityId}
        [HttpGet("attachments/{entityType}/{entityId}")]
        public async Task<IActionResult> GetFileAttachments(string entityType, int entityId)
        {
            try
            {
                var attachments = await _auditRepository.GetFileAttachmentsAsync(entityType, entityId);

                var dtos = attachments.Select(a => new FileAttachmentDTO
                {
                    AttachmentId = a.AttachmentId,
                    FileName = a.FileName,
                    FileSize = a.FileSize,
                    FileType = a.FileType,
                    FilePath = a.FilePath,
                    FileUrl = a.FileUrl,
                    EntityType = a.EntityType,
                    EntityId = a.EntityId,
                    UploadedByUserId = a.UploadedByUserId,
                    UploadedByUsername = a.UploadedByUsername,
                    UploadedByFullName = a.UploadedByFullName,
                    CreatedAt = a.CreatedAt
                }).ToList();

                return Ok(ApiResponse<List<FileAttachmentDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving attachments", ex.Message));
            }
        }

        // POST: api/audit/attachments
        [HttpPost("attachments")]
        public async Task<IActionResult> CreateFileAttachment([FromBody] CreateFileAttachmentRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var attachment = await _auditRepository.CreateFileAttachmentAsync(currentUserId, request);

                var dto = new FileAttachmentDTO
                {
                    AttachmentId = attachment.AttachmentId,
                    FileName = attachment.FileName,
                    FileSize = attachment.FileSize,
                    FileType = attachment.FileType,
                    FilePath = attachment.FilePath,
                    FileUrl = attachment.FileUrl,
                    EntityType = attachment.EntityType,
                    EntityId = attachment.EntityId,
                    UploadedByUserId = attachment.UploadedByUserId,
                    UploadedByUsername = attachment.UploadedByUsername,
                    UploadedByFullName = attachment.UploadedByFullName,
                    CreatedAt = attachment.CreatedAt
                };

                return Ok(ApiResponse<FileAttachmentDTO>.SuccessResponse(dto, "Attachment created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating attachment", ex.Message));
            }
        }

        // DELETE: api/audit/attachments/{id}
        [HttpDelete("attachments/{id}")]
        public async Task<IActionResult> DeleteFileAttachment(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var success = await _auditRepository.DeleteFileAttachmentAsync(id, currentUserId);

                if (success)
                {
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Attachment deleted successfully"));
                }
                else
                {
                    return NotFound(ApiResponse.ErrorResponse("Attachment not found or unauthorized"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error deleting attachment", ex.Message));
            }
        }

        // ===== ACTIVITY FEED =====

        // GET: api/audit/activity
        [HttpGet("activity")]
        public async Task<IActionResult> GetActivityFeed([FromQuery] GetActivityFeedQueryDTO query)
        {
            try
            {
                var activities = await _auditRepository.GetActivityFeedAsync(query);

                var dtos = activities.Select(a => new ActivityDTO
                {
                    ActivityId = a.ActivityId,
                    UserId = a.UserId,
                    Username = a.Username,
                    FullName = a.FullName,
                    ActivityType = a.ActivityType,
                    ActivityText = a.ActivityText,
                    EntityType = a.EntityType,
                    EntityId = a.EntityId,
                    Metadata = a.Metadata,
                    IsPublic = a.IsPublic,
                    CreatedAt = a.CreatedAt
                }).ToList();

                return Ok(ApiResponse<List<ActivityDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving activity feed", ex.Message));
            }
        }

        // POST: api/audit/activity
        [HttpPost("activity")]
        public async Task<IActionResult> CreateActivity([FromBody] CreateActivityRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var activityId = await _auditRepository.CreateActivityAsync(currentUserId, request);

                return Ok(ApiResponse<object>.SuccessResponse(new { ActivityId = activityId }, "Activity created"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating activity", ex.Message));
            }
        }

        // ===== TAGS =====

        // GET: api/audit/tags
        [HttpGet("tags")]
        public async Task<IActionResult> GetAllTags([FromQuery] string? category = null)
        {
            try
            {
                var tags = await _auditRepository.GetAllTagsAsync(category);

                var dtos = tags.Select(t => new TagDTO
                {
                    TagId = t.TagId,
                    TagName = t.TagName,
                    TagColor = t.TagColor,
                    Category = t.Category,
                    UsageCount = t.UsageCount,
                    CreatedByUserId = t.CreatedByUserId,
                    CreatedAt = t.CreatedAt
                }).ToList();

                return Ok(ApiResponse<List<TagDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving tags", ex.Message));
            }
        }

        // POST: api/audit/tags
        [HttpPost("tags")]
        public async Task<IActionResult> CreateTag([FromBody] CreateTagRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var tag = await _auditRepository.CreateTagAsync(currentUserId, request);

                var dto = new TagDTO
                {
                    TagId = tag.TagId,
                    TagName = tag.TagName,
                    TagColor = tag.TagColor,
                    Category = tag.Category,
                    UsageCount = tag.UsageCount,
                    CreatedByUserId = tag.CreatedByUserId,
                    CreatedAt = tag.CreatedAt
                };

                return Ok(ApiResponse<TagDTO>.SuccessResponse(dto, "Tag created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating tag", ex.Message));
            }
        }

        // GET: api/audit/tickets/{ticketId}/tags
        [HttpGet("tickets/{ticketId}/tags")]
        public async Task<IActionResult> GetTicketTags(int ticketId)
        {
            try
            {
                var tags = await _auditRepository.GetTicketTagsAsync(ticketId);

                var dtos = tags.Select(t => new TicketTagDTO
                {
                    TagId = t.TagId,
                    TagName = t.TagName,
                    TagColor = t.TagColor,
                    Category = t.Category,
                    AddedByUserId = t.AddedByUserId,
                    CreatedAt = t.CreatedAt
                }).ToList();

                return Ok(ApiResponse<List<TicketTagDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving ticket tags", ex.Message));
            }
        }

        // POST: api/audit/tickets/tags
        [HttpPost("tickets/tags")]
        public async Task<IActionResult> AddTagToTicket([FromBody] AddTagToTicketRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var success = await _auditRepository.AddTagToTicketAsync(request.TicketId, request.TagId, currentUserId);

                if (success)
                {
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Tag added to ticket"));
                }
                else
                {
                    return BadRequest(ApiResponse.ErrorResponse("Tag already added to ticket"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error adding tag to ticket", ex.Message));
            }
        }

        // DELETE: api/audit/tickets/{ticketId}/tags/{tagId}
        [HttpDelete("tickets/{ticketId}/tags/{tagId}")]
        public async Task<IActionResult> RemoveTagFromTicket(int ticketId, int tagId)
        {
            try
            {
                var success = await _auditRepository.RemoveTagFromTicketAsync(ticketId, tagId);

                if (success)
                {
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Tag removed from ticket"));
                }
                else
                {
                    return NotFound(ApiResponse.ErrorResponse("Tag not found on ticket"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error removing tag from ticket", ex.Message));
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }
    }
}
