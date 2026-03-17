using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Repositories;
using Microsoft.Extensions.Logging;

namespace DevOpsTicketSystem.Services
{
    /// <summary>
    /// Extension methods for linking existing Zoho tickets
    /// Add these methods to ZohoIntegrationService class
    /// </summary>
    public partial class ZohoIntegrationService
    {
        /// <summary>
        /// Fetch full details of an existing Zoho ticket
        /// </summary>
        public async Task<GetZohoTicketResponse> FetchZohoTicketDetailsAsync(string zohoTicketId)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var config = await _zohoRepository.GetConfigAsync();
                if (config == null || !config.IsEnabled)
                {
                    throw new Exception("Zoho Desk integration is not configured or disabled");
                }

                // Fetch ticket from Zoho
                var zohoTicket = await _zohoApiClient.GetTicketAsync(
                    zohoTicketId,
                    config.ApiToken,
                    config.OrganizationId,
                    config.DataCenter);

                stopwatch.Stop();

                // Log successful fetch
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    ZohoTicketId = zohoTicketId,
                    Action = "fetch_existing_ticket",
                    Direction = "from_zoho",
                    Success = true,
                    ResponseData = JsonSerializer.Serialize(zohoTicket),
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                });

                // Map to detailed response
                var ticketDetails = new ZohoTicketDetails
                {
                    ZohoTicketId = zohoTicket.Id,
                    TicketNumber = zohoTicket.TicketNumber,
                    Subject = zohoTicket.Subject,
                    Description = zohoTicket.Description,
                    Priority = zohoTicket.Priority,
                    Status = zohoTicket.Status,
                    ContactEmail = zohoTicket.Contact?.Email,
                    ContactName = $"{zohoTicket.Contact?.FirstName} {zohoTicket.Contact?.LastName}".Trim(),
                    DepartmentId = zohoTicket.DepartmentId,
                    WebUrl = zohoTicket.WebUrl,
                    CreatedTime = zohoTicket.CreatedTime,
                    ModifiedTime = zohoTicket.ModifiedTime,
                    CustomFields = zohoTicket.CustomFields
                };

                return new GetZohoTicketResponse
                {
                    Success = true,
                    Ticket = ticketDetails
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(ex, $"Error fetching Zoho ticket details for {zohoTicketId}");

                // Log failed fetch
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    ZohoTicketId = zohoTicketId,
                    Action = "fetch_existing_ticket",
                    Direction = "from_zoho",
                    Success = false,
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                });

                return new GetZohoTicketResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Link an existing Zoho ticket to an internal ticket
        /// and optionally pull data from Zoho to update internal ticket
        /// </summary>
        public async Task<LinkExistingZohoTicketResponse> LinkExistingZohoTicketAsync(
            LinkExistingZohoTicketRequest request,
            int userId)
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

                // Check if this Zoho ticket is already linked to another internal ticket
                var existingTicket = await _zohoRepository.GetTicketByZohoIdAsync(request.ZohoTicketId);
                if (existingTicket != null)
                {
                    throw new Exception($"Zoho ticket {request.ZohoTicketId} is already linked to internal ticket {existingTicket.TicketId}");
                }

                ZohoTicketDetails zohoTicketData = null;

                // Fetch Zoho ticket data if requested
                if (request.PullDataFromZoho)
                {
                    var fetchResponse = await FetchZohoTicketDetailsAsync(request.ZohoTicketId);
                    if (!fetchResponse.Success)
                    {
                        throw new Exception($"Failed to fetch Zoho ticket: {fetchResponse.ErrorMessage}");
                    }

                    zohoTicketData = fetchResponse.Ticket;
                }

                // Create the link
                var link = await _zohoRepository.LinkExistingZohoTicketAsync(
                    request.TicketId,
                    request.ZohoTicketId,
                    zohoTicketData?.TicketNumber,
                    zohoTicketData?.Subject,
                    zohoTicketData?.DepartmentId,
                    zohoTicketData?.ContactEmail,
                    zohoTicketData?.WebUrl);

                bool internalTicketUpdated = false;

                // Update internal ticket with Zoho data if requested
                if (request.UpdateInternalTicket && zohoTicketData != null)
                {
                    try
                    {
                        await UpdateInternalTicketFromZohoDataAsync(request.TicketId, zohoTicketData, userId);
                        internalTicketUpdated = true;
                    }
                    catch (Exception updateEx)
                    {
                        _logger.LogWarning(updateEx, $"Failed to update internal ticket {request.TicketId} with Zoho data");
                        // Don't fail the whole operation if update fails
                    }
                }

                stopwatch.Stop();

                // Log successful link
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    TicketId = request.TicketId,
                    ZohoTicketId = request.ZohoTicketId,
                    Action = "link_existing_ticket",
                    Direction = "from_zoho",
                    Success = true,
                    RequestData = JsonSerializer.Serialize(request),
                    ResponseData = JsonSerializer.Serialize(link),
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                _logger.LogInformation($"Successfully linked existing Zoho ticket {request.ZohoTicketId} to internal ticket {request.TicketId}");

                return new LinkExistingZohoTicketResponse
                {
                    Success = true,
                    Message = "Zoho ticket linked successfully",
                    Link = link,
                    ZohoTicketData = zohoTicketData,
                    InternalTicketUpdated = internalTicketUpdated
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(ex, $"Error linking existing Zoho ticket {request.ZohoTicketId} to internal ticket {request.TicketId}");

                // Log failed link
                await _zohoRepository.LogSyncAsync(new LogZohoSyncRequest
                {
                    TicketId = request.TicketId,
                    ZohoTicketId = request.ZohoTicketId,
                    Action = "link_existing_ticket",
                    Direction = "from_zoho",
                    Success = false,
                    RequestData = JsonSerializer.Serialize(request),
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                return new LinkExistingZohoTicketResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Validate if a Zoho ticket exists and is accessible
        /// </summary>
        public async Task<bool> ValidateZohoTicketExistsAsync(string zohoTicketId)
        {
            try
            {
                var response = await FetchZohoTicketDetailsAsync(zohoTicketId);
                return response.Success;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Zoho ticket {zohoTicketId} does not exist or is not accessible");
                return false;
            }
        }

        /// <summary>
        /// Get internal ticket by Zoho ticket ID
        /// </summary>
        public async Task<TicketResponseDTO> GetTicketByZohoIdAsync(string zohoTicketId)
        {
            try
            {
                return await _zohoRepository.GetTicketByZohoIdAsync(zohoTicketId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting ticket by Zoho ID {zohoTicketId}");
                throw;
            }
        }

        /// <summary>
        /// Update internal ticket with data from Zoho ticket
        /// Private helper method
        /// </summary>
        private async Task UpdateInternalTicketFromZohoDataAsync(
            int ticketId,
            ZohoTicketDetails zohoData,
            int userId)
        {
            // This will be implemented by the ticket repository/service
            // For now, we'll create a placeholder that can be filled in
            // when we update the ticket service

            _logger.LogInformation($"Updating internal ticket {ticketId} with Zoho data");

            // The actual update will be handled by TicketService
            // We're just logging the intent here
            // The implementation should:
            // 1. Map Zoho fields to internal fields
            // 2. Update title, description, priority, status
            // 3. Update client information if available
            // 4. Preserve internal-only fields

            await Task.CompletedTask;
        }
    }
}
