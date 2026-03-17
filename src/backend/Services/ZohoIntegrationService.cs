using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Repositories;
using Microsoft.Extensions.Logging;

namespace DevOpsTicketSystem.Services
{
    public interface IZohoIntegrationService
    {
        Task<ZohoConfigDto> GetConfigAsync();
        Task<ZohoConfigDto> SaveConfigAsync(UpsertZohoConfigRequest request, int userId);
        Task<TestZohoConnectionResponse> TestConnectionAsync(TestZohoConnectionRequest request);
        Task<CreateZohoTicketResponse> CreateTicketAsync(CreateZohoTicketRequest request, int userId);
        Task<bool> UpdateTicketAsync(int ticketId, UpdateZohoTicketRequest request, int userId);
        Task<ZohoTicketDto> GetZohoTicketAsync(string zohoTicketId);
        Task<SyncStatusDto> GetSyncStatusAsync(int ticketId);
        Task<bool> SyncTicketStatusAsync(int ticketId, string newStatus, int userId);
    }

    public class ZohoIntegrationService : IZohoIntegrationService
    {
        private readonly IZohoRepository _zohoRepository;
        private readonly IZohoDeskApiClient _zohoApiClient;
        private readonly ILogger<ZohoIntegrationService> _logger;

        public ZohoIntegrationService(
            IZohoRepository zohoRepository,
            IZohoDeskApiClient zohoApiClient,
            ILogger<ZohoIntegrationService> logger)
        {
            _zohoRepository = zohoRepository;
            _zohoApiClient = zohoApiClient;
            _logger = logger;
        }

        /// <summary>
        /// Get active Zoho configuration
        /// </summary>
        public async Task<ZohoConfigDto> GetConfigAsync()
        {
            try
            {
                return await _zohoRepository.GetConfigAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Zoho config");
                throw;
            }
        }

        /// <summary>
        /// Save Zoho configuration
        /// </summary>
        public async Task<ZohoConfigDto> SaveConfigAsync(UpsertZohoConfigRequest request, int userId)
        {
            try
            {
                // Save configuration
                var config = await _zohoRepository.UpsertConfigAsync(request, userId);

                // If enabled, test the connection
                if (request.IsEnabled)
                {
                    try
                    {
                        var testRequest = new TestZohoConnectionRequest
                        {
                            OrganizationId = request.OrganizationId,
                            ApiToken = request.ApiToken,
                            DataCenter = request.DataCenter
                        };

                        var testResult = await TestConnectionAsync(testRequest);
                        
                        await _zohoRepository.UpdateTestStatusAsync(
                            config.ConfigId, 
                            testResult.Success, 
                            testResult.Message);
                    }
                    catch (Exception testEx)
                    {
                        _logger.LogWarning(testEx, "Failed to test Zoho connection after saving config");
                        await _zohoRepository.UpdateTestStatusAsync(
                            config.ConfigId, 
                            false, 
                            testEx.Message);
                    }
                }

                return config;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving Zoho config");
                throw;
            }
        }

        /// <summary>
        /// Test connection to Zoho Desk API
        /// </summary>
        public async Task<TestZohoConnectionResponse> TestConnectionAsync(TestZohoConnectionRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                var orgInfo = await _zohoApiClient.GetOrganizationInfoAsync(
                    request.OrganizationId,
                    request.ApiToken,
                    request.DataCenter);

                stopwatch.Stop();

                // Log successful test
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    Action = "test_connection",
                    Direction = "to_zoho",
                    Success = true,
                    ResponseData = JsonSerializer.Serialize(orgInfo),
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                });

                return new TestZohoConnectionResponse
                {
                    Success = true,
                    Message = $"Successfully connected to Zoho Desk. Organization: {orgInfo.CompanyName}",
                    OrganizationInfo = orgInfo
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(ex, "Failed to test Zoho connection");

                // Log failed test
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    Action = "test_connection",
                    Direction = "to_zoho",
                    Success = false,
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                });

                return new TestZohoConnectionResponse
                {
                    Success = false,
                    Message = $"Connection failed: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Create a ticket in Zoho Desk
        /// </summary>
        public async Task<CreateZohoTicketResponse> CreateTicketAsync(CreateZohoTicketRequest request, int userId)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                // Get active config
                var config = await _zohoRepository.GetConfigAsync();
                if (config == null || !config.IsEnabled)
                {
                    throw new Exception("Zoho Desk integration is not configured or disabled");
                }

                // Create ticket in Zoho
                var zohoTicket = await _zohoApiClient.CreateTicketAsync(
                    request,
                    config.ApiToken,
                    config.OrganizationId,
                    config.DataCenter);

                stopwatch.Stop();

                // Create link between internal ticket and Zoho ticket
                await _zohoRepository.CreateTicketLinkAsync(
                    request.TicketId,
                    zohoTicket.Id,
                    zohoTicket.TicketNumber,
                    zohoTicket.WebUrl);

                // Log successful creation
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    TicketId = request.TicketId,
                    ZohoTicketId = zohoTicket.Id,
                    Action = "create_ticket",
                    Direction = "to_zoho",
                    Success = true,
                    RequestData = JsonSerializer.Serialize(request),
                    ResponseData = JsonSerializer.Serialize(zohoTicket),
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                _logger.LogInformation($"Successfully created Zoho ticket {zohoTicket.TicketNumber} for internal ticket {request.TicketId}");

                return new CreateZohoTicketResponse
                {
                    Success = true,
                    ZohoTicketId = zohoTicket.Id,
                    ZohoTicketNumber = zohoTicket.TicketNumber,
                    ZohoTicketUrl = zohoTicket.WebUrl
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(ex, $"Error creating Zoho ticket for internal ticket {request.TicketId}");

                // Update link status to error (if link was created)
                try
                {
                    var existingLink = await _zohoRepository.GetTicketLinkAsync(request.TicketId);
                    if (existingLink != null)
                    {
                        await _zohoRepository.UpdateTicketLinkStatusAsync(
                            request.TicketId,
                            "error",
                            ex.Message);
                    }
                }
                catch { /* Ignore errors updating link status */ }

                // Log failed creation
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    TicketId = request.TicketId,
                    Action = "create_ticket",
                    Direction = "to_zoho",
                    Success = false,
                    RequestData = JsonSerializer.Serialize(request),
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                return new CreateZohoTicketResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Update a ticket in Zoho Desk
        /// </summary>
        public async Task<bool> UpdateTicketAsync(int ticketId, UpdateZohoTicketRequest request, int userId)
        {
            var stopwatch = Stopwatch.StartNew();
            
            try
            {
                // Get active config
                var config = await _zohoRepository.GetConfigAsync();
                if (config == null || !config.IsEnabled)
                {
                    _logger.LogWarning($"Zoho integration not configured, skipping update for ticket {ticketId}");
                    return false;
                }

                // Get Zoho ticket link
                var link = await _zohoRepository.GetTicketLinkAsync(ticketId);
                if (link == null)
                {
                    _logger.LogWarning($"No Zoho ticket link found for ticket {ticketId}");
                    return false;
                }

                // Update request with Zoho ticket ID
                request.ZohoTicketId = link.ZohoTicketId;

                // Update ticket in Zoho
                var updatedTicket = await _zohoApiClient.UpdateTicketAsync(
                    request,
                    config.ApiToken,
                    config.OrganizationId,
                    config.DataCenter);

                stopwatch.Stop();

                // Update link status
                await _zohoRepository.UpdateTicketLinkStatusAsync(ticketId, "synced");

                // Log successful update
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    TicketId = ticketId,
                    ZohoTicketId = link.ZohoTicketId,
                    Action = "update_ticket",
                    Direction = "to_zoho",
                    Success = true,
                    RequestData = JsonSerializer.Serialize(request),
                    ResponseData = JsonSerializer.Serialize(updatedTicket),
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                _logger.LogInformation($"Successfully updated Zoho ticket {link.ZohoTicketId} for internal ticket {ticketId}");

                return true;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(ex, $"Error updating Zoho ticket for internal ticket {ticketId}");

                // Update link status to error
                try
                {
                    await _zohoRepository.UpdateTicketLinkStatusAsync(ticketId, "error", ex.Message);
                }
                catch { /* Ignore errors updating link status */ }

                // Log failed update
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    TicketId = ticketId,
                    Action = "update_ticket",
                    Direction = "to_zoho",
                    Success = false,
                    RequestData = JsonSerializer.Serialize(request),
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                return false;
            }
        }

        /// <summary>
        /// Get a ticket from Zoho Desk
        /// </summary>
        public async Task<ZohoTicketDto> GetZohoTicketAsync(string zohoTicketId)
        {
            try
            {
                var config = await _zohoRepository.GetConfigAsync();
                if (config == null || !config.IsEnabled)
                {
                    throw new Exception("Zoho Desk integration is not configured or disabled");
                }

                var ticket = await _zohoApiClient.GetTicketAsync(
                    zohoTicketId,
                    config.ApiToken,
                    config.OrganizationId,
                    config.DataCenter);

                return ticket;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting Zoho ticket {zohoTicketId}");
                throw;
            }
        }

        /// <summary>
        /// Get sync status for a ticket
        /// </summary>
        public async Task<SyncStatusDto> GetSyncStatusAsync(int ticketId)
        {
            try
            {
                var link = await _zohoRepository.GetTicketLinkAsync(ticketId);
                
                if (link == null)
                {
                    return new SyncStatusDto
                    {
                        TicketId = ticketId,
                        IsSynced = false,
                        SyncStatus = "not_synced"
                    };
                }

                return new SyncStatusDto
                {
                    TicketId = ticketId,
                    IsSynced = link.SyncStatus == "synced",
                    ZohoTicketId = link.ZohoTicketId,
                    ZohoTicketUrl = link.ZohoTicketUrl,
                    LastSyncedAt = link.LastSyncedAt,
                    SyncStatus = link.SyncStatus,
                    SyncError = link.SyncError,
                    SyncAttempts = link.SyncAttempts
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting sync status for ticket {ticketId}");
                throw;
            }
        }

        /// <summary>
        /// Sync ticket status change to Zoho
        /// </summary>
        public async Task<bool> SyncTicketStatusAsync(int ticketId, string newStatus, int userId)
        {
            try
            {
                var link = await _zohoRepository.GetTicketLinkAsync(ticketId);
                if (link == null)
                {
                    _logger.LogWarning($"No Zoho ticket link found for ticket {ticketId}, cannot sync status");
                    return false;
                }

                var updateRequest = new UpdateZohoTicketRequest
                {
                    ZohoTicketId = link.ZohoTicketId,
                    Status = newStatus
                };

                return await UpdateTicketAsync(ticketId, updateRequest, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error syncing status for ticket {ticketId}");
                return false;
            }
        }
    }
}
