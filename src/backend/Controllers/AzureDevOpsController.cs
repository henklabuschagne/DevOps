using System;
using System.Security.Claims;
using System.Threading.Tasks;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Repositories;
using DevOpsTicketSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace DevOpsTicketSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AzureDevOpsController : ControllerBase
    {
        private readonly IAzureDevOpsIntegrationService _azureDevOpsService;
        private readonly IAzureDevOpsRepository _repository;
        private readonly ILogger<AzureDevOpsController> _logger;

        public AzureDevOpsController(
            IAzureDevOpsIntegrationService azureDevOpsService,
            IAzureDevOpsRepository repository,
            ILogger<AzureDevOpsController> logger)
        {
            _azureDevOpsService = azureDevOpsService;
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Get current user ID from JWT claims
        /// </summary>
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        /// <summary>
        /// GET /api/azuredevops/config
        /// Get active Azure DevOps configuration
        /// </summary>
        [HttpGet("config")]
        public async Task<ActionResult<AzureDevOpsConfigDto>> GetConfig()
        {
            try
            {
                var config = await _azureDevOpsService.GetConfigAsync();

                if (config == null)
                {
                    return NotFound(new { message = "No Azure DevOps configuration found" });
                }

                // Don't expose PAT in response (security)
                config.PersonalAccessToken = "***REDACTED***";

                return Ok(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Azure DevOps config");
                return StatusCode(500, new { message = "Error retrieving configuration", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/azuredevops/config
        /// Save or update Azure DevOps configuration
        /// Requires admin role
        /// </summary>
        [HttpPost("config")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<AzureDevOpsConfigDto>> SaveConfig([FromBody] UpsertAzureDevOpsConfigRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var config = await _azureDevOpsService.SaveConfigAsync(request, userId);

                // Don't expose PAT in response
                config.PersonalAccessToken = "***REDACTED***";

                return Ok(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving Azure DevOps config");
                return StatusCode(500, new { message = "Error saving configuration", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/azuredevops/test-connection
        /// Test connection to Azure DevOps API
        /// Requires admin role
        /// </summary>
        [HttpPost("test-connection")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<TestAzureDevOpsConnectionResponse>> TestConnection(
            [FromBody] TestAzureDevOpsConnectionRequest request)
        {
            try
            {
                var result = await _azureDevOpsService.TestConnectionAsync(request);

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing Azure DevOps connection");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error testing connection",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// POST /api/azuredevops/workitems
        /// Create a work item in Azure DevOps
        /// </summary>
        [HttpPost("workitems")]
        public async Task<ActionResult<CreateWorkItemResponse>> CreateWorkItem([FromBody] CreateWorkItemRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _azureDevOpsService.CreateWorkItemAsync(request, userId);

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating work item for ticket {request.TicketId}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error creating work item",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// PUT /api/azuredevops/workitems/{ticketId}
        /// Update a work item in Azure DevOps
        /// </summary>
        [HttpPut("workitems/{ticketId}")]
        public async Task<ActionResult> UpdateWorkItem(int ticketId, [FromBody] UpdateWorkItemRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var success = await _azureDevOpsService.UpdateWorkItemAsync(ticketId, request, userId);

                if (success)
                {
                    return Ok(new { success = true, message = "Work item updated successfully" });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to update work item" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating work item for ticket {ticketId}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error updating work item",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// GET /api/azuredevops/workitems/{workItemId}
        /// Get a work item from Azure DevOps
        /// </summary>
        [HttpGet("workitems/{workItemId}")]
        public async Task<ActionResult<AzureDevOpsWorkItem>> GetWorkItem(string workItemId)
        {
            try
            {
                var workItem = await _azureDevOpsService.GetWorkItemAsync(workItemId);
                return Ok(workItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting work item {workItemId}");
                return StatusCode(500, new
                {
                    message = "Error retrieving work item",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// GET /api/azuredevops/links/{ticketId}
        /// Get work item link for a ticket
        /// </summary>
        [HttpGet("links/{ticketId}")]
        public async Task<ActionResult<AzureDevOpsWorkItemLinkDto>> GetWorkItemLink(int ticketId)
        {
            try
            {
                var link = await _azureDevOpsService.GetWorkItemLinkAsync(ticketId);

                if (link == null)
                {
                    return NotFound(new { message = $"No work item link found for ticket {ticketId}" });
                }

                return Ok(link);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting work item link for ticket {ticketId}");
                return StatusCode(500, new
                {
                    message = "Error retrieving work item link",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// POST /api/azuredevops/sync-status/{ticketId}
        /// Manually sync a ticket's status to Azure DevOps
        /// </summary>
        [HttpPost("sync-status/{ticketId}")]
        public async Task<ActionResult> SyncTicketStatus(int ticketId, [FromBody] SyncStatusRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var success = await _azureDevOpsService.SyncTicketStatusAsync(ticketId, request.Status, userId);

                if (success)
                {
                    return Ok(new { success = true, message = "Status synced successfully" });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to sync status" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error syncing status for ticket {ticketId}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error syncing status",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// GET /api/azuredevops/sync-logs
        /// Get sync logs with optional filtering by ticket ID
        /// </summary>
        [HttpGet("sync-logs")]
        public async Task<ActionResult> GetSyncLogs(
            [FromQuery] int? ticketId = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var (logs, totalCount) = await _repository.GetSyncLogsAsync(ticketId, pageNumber, pageSize);

                return Ok(new
                {
                    logs,
                    totalCount,
                    pageNumber,
                    pageSize,
                    totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sync logs");
                return StatusCode(500, new
                {
                    message = "Error retrieving sync logs",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// GET /api/azuredevops/health
        /// Health check endpoint for Azure DevOps integration
        /// </summary>
        [HttpGet("health")]
        [AllowAnonymous]
        public async Task<ActionResult> HealthCheck()
        {
            try
            {
                var config = await _azureDevOpsService.GetConfigAsync();

                if (config == null)
                {
                    return Ok(new
                    {
                        status = "not_configured",
                        message = "Azure DevOps integration is not configured",
                        timestamp = DateTime.UtcNow
                    });
                }

                if (!config.IsEnabled)
                {
                    return Ok(new
                    {
                        status = "disabled",
                        message = "Azure DevOps integration is disabled",
                        timestamp = DateTime.UtcNow
                    });
                }

                return Ok(new
                {
                    status = "configured",
                    message = "Azure DevOps integration is configured and enabled",
                    organization = config.Organization,
                    project = config.Project,
                    workItemType = config.WorkItemType,
                    lastTestAt = config.LastTestAt,
                    lastTestStatus = config.LastTestStatus,
                    lastTestMessage = config.LastTestMessage,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking Azure DevOps integration health");
                return StatusCode(500, new
                {
                    status = "error",
                    message = "Error checking integration health",
                    error = ex.Message,
                    timestamp = DateTime.UtcNow
                });
            }
        }
    }

    // Request DTOs for controller endpoints
    public class SyncStatusRequest
    {
        public string Status { get; set; }
    }
}
