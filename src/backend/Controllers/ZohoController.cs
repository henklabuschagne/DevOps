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
    public class ZohoController : ControllerBase
    {
        private readonly IZohoIntegrationService _zohoService;
        private readonly IZohoRepository _zohoRepository;
        private readonly ILogger<ZohoController> _logger;

        public ZohoController(
            IZohoIntegrationService zohoService,
            IZohoRepository zohoRepository,
            ILogger<ZohoController> logger)
        {
            _zohoService = zohoService;
            _zohoRepository = zohoRepository;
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
        /// GET /api/zoho/config
        /// Get active Zoho Desk configuration
        /// </summary>
        [HttpGet("config")]
        public async Task<ActionResult<ZohoConfigDto>> GetConfig()
        {
            try
            {
                var config = await _zohoService.GetConfigAsync();
                
                if (config == null)
                {
                    return NotFound(new { message = "No Zoho configuration found" });
                }

                // Don't expose API token in response (security)
                config.ApiToken = "***REDACTED***";

                return Ok(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Zoho config");
                return StatusCode(500, new { message = "Error retrieving Zoho configuration", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/zoho/config
        /// Save or update Zoho Desk configuration
        /// Requires admin role
        /// </summary>
        [HttpPost("config")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<ZohoConfigDto>> SaveConfig([FromBody] UpsertZohoConfigRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var config = await _zohoService.SaveConfigAsync(request, userId);

                // Don't expose API token in response
                config.ApiToken = "***REDACTED***";

                return Ok(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving Zoho config");
                return StatusCode(500, new { message = "Error saving Zoho configuration", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/zoho/test-connection
        /// Test connection to Zoho Desk API
        /// Requires admin role
        /// </summary>
        [HttpPost("test-connection")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<TestZohoConnectionResponse>> TestConnection([FromBody] TestZohoConnectionRequest request)
        {
            try
            {
                var result = await _zohoService.TestConnectionAsync(request);
                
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
                _logger.LogError(ex, "Error testing Zoho connection");
                return StatusCode(500, new { 
                    success = false,
                    message = "Error testing connection",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// POST /api/zoho/tickets
        /// Create a ticket in Zoho Desk
        /// </summary>
        [HttpPost("tickets")]
        public async Task<ActionResult<CreateZohoTicketResponse>> CreateTicket([FromBody] CreateZohoTicketRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _zohoService.CreateTicketAsync(request, userId);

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
                _logger.LogError(ex, $"Error creating Zoho ticket for ticket {request.TicketId}");
                return StatusCode(500, new { 
                    success = false,
                    message = "Error creating ticket in Zoho",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// PUT /api/zoho/tickets/{ticketId}
        /// Update a ticket in Zoho Desk
        /// </summary>
        [HttpPut("tickets/{ticketId}")]
        public async Task<ActionResult> UpdateTicket(int ticketId, [FromBody] UpdateZohoTicketRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var success = await _zohoService.UpdateTicketAsync(ticketId, request, userId);

                if (success)
                {
                    return Ok(new { success = true, message = "Ticket updated successfully in Zoho" });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to update ticket in Zoho" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating Zoho ticket for ticket {ticketId}");
                return StatusCode(500, new { 
                    success = false,
                    message = "Error updating ticket in Zoho",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// GET /api/zoho/tickets/{zohoTicketId}
        /// Get a ticket from Zoho Desk by Zoho ticket ID
        /// </summary>
        [HttpGet("tickets/{zohoTicketId}")]
        public async Task<ActionResult<ZohoTicketDto>> GetTicket(string zohoTicketId)
        {
            try
            {
                var ticket = await _zohoService.GetZohoTicketAsync(zohoTicketId);
                return Ok(ticket);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting Zoho ticket {zohoTicketId}");
                return StatusCode(500, new { 
                    message = "Error retrieving ticket from Zoho",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// GET /api/zoho/sync-status/{ticketId}
        /// Get sync status for an internal ticket
        /// </summary>
        [HttpGet("sync-status/{ticketId}")]
        public async Task<ActionResult<SyncStatusDto>> GetSyncStatus(int ticketId)
        {
            try
            {
                var status = await _zohoService.GetSyncStatusAsync(ticketId);
                return Ok(status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting sync status for ticket {ticketId}");
                return StatusCode(500, new { 
                    message = "Error retrieving sync status",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// POST /api/zoho/sync-status/{ticketId}
        /// Manually sync a ticket's status to Zoho
        /// </summary>
        [HttpPost("sync-status/{ticketId}")]
        public async Task<ActionResult> SyncTicketStatus(int ticketId, [FromBody] SyncTicketStatusRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var success = await _zohoService.SyncTicketStatusAsync(ticketId, request.Status, userId);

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
                return StatusCode(500, new { 
                    success = false,
                    message = "Error syncing status",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// GET /api/zoho/sync-logs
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
                var (logs, totalCount) = await _zohoRepository.GetSyncLogsAsync(ticketId, pageNumber, pageSize);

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
                _logger.LogError(ex, "Error getting Zoho sync logs");
                return StatusCode(500, new { 
                    message = "Error retrieving sync logs",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// GET /api/zoho/health
        /// Health check endpoint for Zoho integration
        /// </summary>
        [HttpGet("health")]
        [AllowAnonymous]
        public async Task<ActionResult> HealthCheck()
        {
            try
            {
                var config = await _zohoService.GetConfigAsync();

                if (config == null)
                {
                    return Ok(new
                    {
                        status = "not_configured",
                        message = "Zoho Desk integration is not configured",
                        timestamp = DateTime.UtcNow
                    });
                }

                if (!config.IsEnabled)
                {
                    return Ok(new
                    {
                        status = "disabled",
                        message = "Zoho Desk integration is disabled",
                        timestamp = DateTime.UtcNow
                    });
                }

                return Ok(new
                {
                    status = "configured",
                    message = "Zoho Desk integration is configured and enabled",
                    organizationId = config.OrganizationId,
                    dataCenter = config.DataCenter,
                    lastTestAt = config.LastTestAt,
                    lastTestStatus = config.LastTestStatus,
                    lastTestMessage = config.LastTestMessage,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking Zoho integration health");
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
    public class SyncTicketStatusRequest
    {
        public string Status { get; set; }
    }
}
