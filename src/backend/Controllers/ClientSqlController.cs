using System;
using System.Collections.Generic;
using System.Linq;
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
    public class ClientSqlController : ControllerBase
    {
        private readonly IClientSqlIntegrationService _service;
        private readonly IClientSqlRepository _repository;
        private readonly ILogger<ClientSqlController> _logger;

        public ClientSqlController(
            IClientSqlIntegrationService service,
            IClientSqlRepository repository,
            ILogger<ClientSqlController> logger)
        {
            _service = service;
            _repository = repository;
            _logger = logger;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        /// <summary>
        /// GET /api/clientsql/configs
        /// Get all SQL connection configurations
        /// </summary>
        [HttpGet("configs")]
        public async Task<ActionResult<List<ClientSqlConfigDto>>> GetConfigs([FromQuery] bool? isEnabled = null)
        {
            try
            {
                var configs = await _service.GetConfigsAsync(isEnabled);

                // Redact sensitive info
                foreach (var config in configs)
                {
                    config.Password = "***REDACTED***";
                    if (!string.IsNullOrEmpty(config.ConnectionString))
                    {
                        config.ConnectionString = "***REDACTED***";
                    }
                }

                return Ok(configs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting SQL configs");
                return StatusCode(500, new { message = "Error retrieving configurations", error = ex.Message });
            }
        }

        /// <summary>
        /// GET /api/clientsql/configs/{id}
        /// Get single SQL connection configuration
        /// </summary>
        [HttpGet("configs/{id}")]
        public async Task<ActionResult<ClientSqlConfigDto>> GetConfig(int id)
        {
            try
            {
                var config = await _service.GetConfigAsync(id);

                if (config == null)
                {
                    return NotFound(new { message = $"Configuration {id} not found" });
                }

                // Redact sensitive info
                config.Password = "***REDACTED***";
                config.ConnectionString = "***REDACTED***";

                return Ok(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting SQL config {id}");
                return StatusCode(500, new { message = "Error retrieving configuration", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/clientsql/configs
        /// Create or update SQL connection configuration
        /// Requires admin role
        /// </summary>
        [HttpPost("configs")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<ClientSqlConfigDto>> SaveConfig([FromBody] UpsertClientSqlConfigRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var config = await _service.SaveConfigAsync(request, userId);

                // Redact sensitive info
                config.Password = "***REDACTED***";
                config.ConnectionString = "***REDACTED***";

                return Ok(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving SQL config");
                return StatusCode(500, new { message = "Error saving configuration", error = ex.Message });
            }
        }

        /// <summary>
        /// DELETE /api/clientsql/configs/{id}
        /// Delete SQL connection configuration
        /// Requires admin role
        /// </summary>
        [HttpDelete("configs/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult> DeleteConfig(int id)
        {
            try
            {
                var success = await _service.DeleteConfigAsync(id);

                if (success)
                {
                    return Ok(new { success = true, message = "Configuration deleted successfully" });
                }
                else
                {
                    return BadRequest(new { success = false, message = "Failed to delete configuration" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting SQL config {id}");
                return StatusCode(500, new { message = "Error deleting configuration", error = ex.Message });
            }
        }

        /// <summary>
        /// POST /api/clientsql/test-connection
        /// Test connection to external SQL Server
        /// Requires admin role
        /// </summary>
        [HttpPost("test-connection")]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<TestClientSqlConnectionResponse>> TestConnection(
            [FromBody] TestClientSqlConnectionRequest request)
        {
            try
            {
                var result = await _service.TestConnectionAsync(request);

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
                _logger.LogError(ex, "Error testing SQL connection");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error testing connection",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// POST /api/clientsql/sync
        /// Sync clients from external SQL database
        /// </summary>
        [HttpPost("sync")]
        public async Task<ActionResult<SyncClientsResponse>> SyncClients([FromBody] SyncClientsRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _service.SyncClientsAsync(request, userId);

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
                _logger.LogError(ex, "Error syncing clients from SQL");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error syncing clients",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// POST /api/clientsql/execute-query
        /// Execute custom query on external SQL database
        /// </summary>
        [HttpPost("execute-query")]
        public async Task<ActionResult<ExecuteQueryResponse>> ExecuteQuery([FromBody] ExecuteQueryRequest request)
        {
            try
            {
                var result = await _service.ExecuteQueryAsync(request);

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
                _logger.LogError(ex, "Error executing query");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error executing query",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// GET /api/clientsql/tables/{configId}
        /// Get tables from external SQL database
        /// </summary>
        [HttpGet("tables/{configId}")]
        public async Task<ActionResult<GetTablesResponse>> GetTables(int configId)
        {
            try
            {
                var result = await _service.GetTablesAsync(new GetTablesRequest { ConfigId = configId });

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
                _logger.LogError(ex, $"Error getting tables for config {configId}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error getting tables",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// GET /api/clientsql/columns/{configId}/{tableName}
        /// Get columns for a table
        /// </summary>
        [HttpGet("columns/{configId}/{tableName}")]
        public async Task<ActionResult<GetTableColumnsResponse>> GetTableColumns(int configId, string tableName)
        {
            try
            {
                var result = await _service.GetTableColumnsAsync(new GetTableColumnsRequest
                {
                    ConfigId = configId,
                    TableName = tableName
                });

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
                _logger.LogError(ex, $"Error getting columns for table {tableName}");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error getting table columns",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// POST /api/clientsql/preview
        /// Preview sync results without actually syncing
        /// </summary>
        [HttpPost("preview")]
        public async Task<ActionResult<PreviewSyncResponse>> PreviewSync([FromBody] PreviewSyncRequest request)
        {
            try
            {
                var result = await _service.PreviewSyncAsync(request);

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
                _logger.LogError(ex, "Error previewing sync");
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error previewing sync",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// GET /api/clientsql/sync-logs
        /// Get sync logs with optional filtering
        /// </summary>
        [HttpGet("sync-logs")]
        public async Task<ActionResult> GetSyncLogs(
            [FromQuery] int? configId = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var (logs, totalCount) = await _repository.GetSyncLogsAsync(configId, pageNumber, pageSize);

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
        /// GET /api/clientsql/health
        /// Health check endpoint for SQL integrations
        /// </summary>
        [HttpGet("health")]
        [AllowAnonymous]
        public async Task<ActionResult> HealthCheck()
        {
            try
            {
                var configs = await _service.GetConfigsAsync(isEnabled: true);

                if (configs.Count == 0)
                {
                    return Ok(new
                    {
                        status = "not_configured",
                        message = "No SQL integrations configured",
                        timestamp = DateTime.UtcNow
                    });
                }

                return Ok(new
                {
                    status = "configured",
                    message = $"{configs.Count} SQL integration(s) configured",
                    configurationsCount = configs.Count,
                    configurations = configs.Select(c => new
                    {
                        c.ConfigId,
                        c.Name,
                        c.ServerAddress,
                        c.DatabaseName,
                        c.SyncSchedule,
                        c.LastSyncAt,
                        c.SyncStatus,
                        c.LastTestStatus
                    }),
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking SQL integration health");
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
}
