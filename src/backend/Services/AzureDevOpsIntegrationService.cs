using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Repositories;
using Microsoft.Extensions.Logging;

namespace DevOpsTicketSystem.Services
{
    public interface IAzureDevOpsIntegrationService
    {
        Task<AzureDevOpsConfigDto> GetConfigAsync();
        Task<AzureDevOpsConfigDto> SaveConfigAsync(UpsertAzureDevOpsConfigRequest request, int userId);
        Task<TestAzureDevOpsConnectionResponse> TestConnectionAsync(TestAzureDevOpsConnectionRequest request);
        Task<CreateWorkItemResponse> CreateWorkItemAsync(CreateWorkItemRequest request, int userId);
        Task<bool> UpdateWorkItemAsync(int ticketId, UpdateWorkItemRequest request, int userId);
        Task<AzureDevOpsWorkItem> GetWorkItemAsync(string workItemId);
        Task<AzureDevOpsWorkItemLinkDto> GetWorkItemLinkAsync(int ticketId);
        Task<bool> SyncTicketStatusAsync(int ticketId, string newStatus, int userId);
    }

    public class AzureDevOpsIntegrationService : IAzureDevOpsIntegrationService
    {
        private readonly IAzureDevOpsRepository _repository;
        private readonly IAzureDevOpsApiClient _apiClient;
        private readonly ILogger<AzureDevOpsIntegrationService> _logger;

        public AzureDevOpsIntegrationService(
            IAzureDevOpsRepository repository,
            IAzureDevOpsApiClient apiClient,
            ILogger<AzureDevOpsIntegrationService> logger)
        {
            _repository = repository;
            _apiClient = apiClient;
            _logger = logger;
        }

        /// <summary>
        /// Get active Azure DevOps configuration
        /// </summary>
        public async Task<AzureDevOpsConfigDto> GetConfigAsync()
        {
            try
            {
                return await _repository.GetConfigAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Azure DevOps config");
                throw;
            }
        }

        /// <summary>
        /// Save Azure DevOps configuration
        /// </summary>
        public async Task<AzureDevOpsConfigDto> SaveConfigAsync(UpsertAzureDevOpsConfigRequest request, int userId)
        {
            try
            {
                // Save configuration
                var config = await _repository.UpsertConfigAsync(request, userId);

                // If enabled, test the connection
                if (request.IsEnabled)
                {
                    try
                    {
                        var testRequest = new TestAzureDevOpsConnectionRequest
                        {
                            Organization = request.Organization,
                            Project = request.Project,
                            PersonalAccessToken = request.PersonalAccessToken
                        };

                        var testResult = await TestConnectionAsync(testRequest);

                        await _repository.UpdateTestStatusAsync(
                            config.ConfigId,
                            testResult.Success,
                            testResult.Message);
                    }
                    catch (Exception testEx)
                    {
                        _logger.LogWarning(testEx, "Failed to test Azure DevOps connection after saving config");
                        await _repository.UpdateTestStatusAsync(
                            config.ConfigId,
                            false,
                            testEx.Message);
                    }
                }

                return config;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving Azure DevOps config");
                throw;
            }
        }

        /// <summary>
        /// Test connection to Azure DevOps API
        /// </summary>
        public async Task<TestAzureDevOpsConnectionResponse> TestConnectionAsync(TestAzureDevOpsConnectionRequest request)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var projectInfo = await _apiClient.GetProjectAsync(
                    request.Organization,
                    request.Project,
                    request.PersonalAccessToken);

                stopwatch.Stop();

                // Log successful test
                await _repository.LogSyncAsync(new LogAzureDevOpsSyncRequest
                {
                    Action = "test_connection",
                    Direction = "to_devops",
                    Success = true,
                    ResponseData = JsonSerializer.Serialize(projectInfo),
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                });

                return new TestAzureDevOpsConnectionResponse
                {
                    Success = true,
                    Message = $"Successfully connected to Azure DevOps. Project: {projectInfo.Name}",
                    ProjectInfo = projectInfo
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(ex, "Failed to test Azure DevOps connection");

                // Log failed test
                await _repository.LogSyncAsync(new LogAzureDevOpsSyncRequest
                {
                    Action = "test_connection",
                    Direction = "to_devops",
                    Success = false,
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                });

                return new TestAzureDevOpsConnectionResponse
                {
                    Success = false,
                    Message = $"Connection failed: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Create a work item in Azure DevOps
        /// </summary>
        public async Task<CreateWorkItemResponse> CreateWorkItemAsync(CreateWorkItemRequest request, int userId)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Get active config
                var config = await _repository.GetConfigAsync();
                if (config == null || !config.IsEnabled)
                {
                    throw new Exception("Azure DevOps integration is not configured or disabled");
                }

                // Set defaults from config if not provided
                if (string.IsNullOrEmpty(request.WorkItemType))
                    request.WorkItemType = config.WorkItemType;

                if (string.IsNullOrEmpty(request.AreaPath))
                    request.AreaPath = config.AreaPath;

                if (string.IsNullOrEmpty(request.IterationPath))
                    request.IterationPath = config.IterationPath;

                if (string.IsNullOrEmpty(request.AssignedTo))
                    request.AssignedTo = config.DefaultAssignedTo;

                // Create work item in Azure DevOps
                var workItem = await _apiClient.CreateWorkItemAsync(
                    request,
                    config.Organization,
                    config.Project,
                    config.PersonalAccessToken);

                stopwatch.Stop();

                // Create link between internal ticket and work item
                await _repository.CreateWorkItemLinkAsync(
                    request.TicketId,
                    workItem.Id,
                    request.WorkItemType,
                    workItem.Url);

                // Log successful creation
                await _repository.LogSyncAsync(new LogAzureDevOpsSyncRequest
                {
                    TicketId = request.TicketId,
                    WorkItemId = workItem.Id,
                    Action = "create_workitem",
                    Direction = "to_devops",
                    Success = true,
                    RequestData = JsonSerializer.Serialize(request),
                    ResponseData = JsonSerializer.Serialize(workItem),
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                _logger.LogInformation($"Successfully created Azure DevOps work item {workItem.Id} for ticket {request.TicketId}");

                return new CreateWorkItemResponse
                {
                    Success = true,
                    WorkItemId = workItem.Id,
                    WorkItemUrl = workItem.Url
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(ex, $"Error creating work item for ticket {request.TicketId}");

                // Update link status to error (if link was created)
                try
                {
                    var existingLink = await _repository.GetWorkItemLinkAsync(request.TicketId);
                    if (existingLink != null)
                    {
                        await _repository.UpdateWorkItemLinkStatusAsync(
                            request.TicketId,
                            "error",
                            ex.Message);
                    }
                }
                catch { /* Ignore errors updating link status */ }

                // Log failed creation
                await _repository.LogSyncAsync(new LogAzureDevOpsSyncRequest
                {
                    TicketId = request.TicketId,
                    Action = "create_workitem",
                    Direction = "to_devops",
                    Success = false,
                    RequestData = JsonSerializer.Serialize(request),
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                return new CreateWorkItemResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Update a work item in Azure DevOps
        /// </summary>
        public async Task<bool> UpdateWorkItemAsync(int ticketId, UpdateWorkItemRequest request, int userId)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Get active config
                var config = await _repository.GetConfigAsync();
                if (config == null || !config.IsEnabled)
                {
                    _logger.LogWarning($"Azure DevOps integration not configured, skipping update for ticket {ticketId}");
                    return false;
                }

                // Get work item link
                var link = await _repository.GetWorkItemLinkAsync(ticketId);
                if (link == null)
                {
                    _logger.LogWarning($"No work item link found for ticket {ticketId}");
                    return false;
                }

                // Set work item ID
                request.WorkItemId = link.WorkItemId;

                // Update work item in Azure DevOps
                var updatedWorkItem = await _apiClient.UpdateWorkItemAsync(
                    request,
                    config.Organization,
                    config.PersonalAccessToken);

                stopwatch.Stop();

                // Update link status
                await _repository.UpdateWorkItemLinkStatusAsync(ticketId, "synced");

                // Log successful update
                await _repository.LogSyncAsync(new LogAzureDevOpsSyncRequest
                {
                    TicketId = ticketId,
                    WorkItemId = link.WorkItemId,
                    Action = "update_workitem",
                    Direction = "to_devops",
                    Success = true,
                    RequestData = JsonSerializer.Serialize(request),
                    ResponseData = JsonSerializer.Serialize(updatedWorkItem),
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                _logger.LogInformation($"Successfully updated work item {link.WorkItemId} for ticket {ticketId}");

                return true;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(ex, $"Error updating work item for ticket {ticketId}");

                // Update link status to error
                try
                {
                    await _repository.UpdateWorkItemLinkStatusAsync(ticketId, "error", ex.Message);
                }
                catch { /* Ignore errors updating link status */ }

                // Log failed update
                await _repository.LogSyncAsync(new LogAzureDevOpsSyncRequest
                {
                    TicketId = ticketId,
                    Action = "update_workitem",
                    Direction = "to_devops",
                    Success = false,
                    RequestData = JsonSerializer.Serialize(request),
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds
                }, userId);

                return false;
            }
        }

        /// <summary>
        /// Get a work item from Azure DevOps
        /// </summary>
        public async Task<AzureDevOpsWorkItem> GetWorkItemAsync(string workItemId)
        {
            try
            {
                var config = await _repository.GetConfigAsync();
                if (config == null || !config.IsEnabled)
                {
                    throw new Exception("Azure DevOps integration is not configured or disabled");
                }

                var workItem = await _apiClient.GetWorkItemAsync(
                    workItemId,
                    config.Organization,
                    config.PersonalAccessToken);

                return workItem;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting work item {workItemId}");
                throw;
            }
        }

        /// <summary>
        /// Get work item link for a ticket
        /// </summary>
        public async Task<AzureDevOpsWorkItemLinkDto> GetWorkItemLinkAsync(int ticketId)
        {
            try
            {
                return await _repository.GetWorkItemLinkAsync(ticketId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting work item link for ticket {ticketId}");
                throw;
            }
        }

        /// <summary>
        /// Sync ticket status change to Azure DevOps
        /// </summary>
        public async Task<bool> SyncTicketStatusAsync(int ticketId, string newStatus, int userId)
        {
            try
            {
                var link = await _repository.GetWorkItemLinkAsync(ticketId);
                if (link == null)
                {
                    _logger.LogWarning($"No work item link found for ticket {ticketId}, cannot sync status");
                    return false;
                }

                var updateRequest = new UpdateWorkItemRequest
                {
                    WorkItemId = link.WorkItemId,
                    State = newStatus
                };

                return await UpdateWorkItemAsync(ticketId, updateRequest, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error syncing status for ticket {ticketId}");
                return false;
            }
        }
    }
}
