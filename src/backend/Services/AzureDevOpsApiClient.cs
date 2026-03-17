using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DevOpsTicketSystem.DTOs;
using Microsoft.Extensions.Logging;

namespace DevOpsTicketSystem.Services
{
    /// <summary>
    /// Azure DevOps REST API Client
    /// API Documentation: https://docs.microsoft.com/en-us/rest/api/azure/devops
    /// </summary>
    public interface IAzureDevOpsApiClient
    {
        Task<AzureDevOpsProjectInfo> GetProjectAsync(string organization, string project, string pat);
        Task<AzureDevOpsWorkItem> CreateWorkItemAsync(CreateWorkItemRequest request, string organization, string project, string pat);
        Task<AzureDevOpsWorkItem> GetWorkItemAsync(string workItemId, string organization, string pat);
        Task<AzureDevOpsWorkItem> UpdateWorkItemAsync(UpdateWorkItemRequest request, string organization, string pat);
        Task<List<WorkItemTypeInfo>> GetWorkItemTypesAsync(string organization, string project, string pat);
    }

    public class AzureDevOpsApiClient : IAzureDevOpsApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AzureDevOpsApiClient> _logger;
        private readonly JsonSerializerOptions _jsonOptions;
        private const string ApiVersion = "7.0"; // Latest API version

        public AzureDevOpsApiClient(HttpClient httpClient, ILogger<AzureDevOpsApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        /// <summary>
        /// Get base URL for Azure DevOps API
        /// </summary>
        private string GetBaseUrl(string organization)
        {
            return $"https://dev.azure.com/{organization}";
        }

        /// <summary>
        /// Set authorization header with Personal Access Token (PAT)
        /// </summary>
        private void SetAuthHeaders(HttpRequestMessage request, string pat)
        {
            // Azure DevOps uses Basic authentication with PAT
            var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($":{pat}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        }

        /// <summary>
        /// Get project information from Azure DevOps
        /// </summary>
        public async Task<AzureDevOpsProjectInfo> GetProjectAsync(string organization, string project, string pat)
        {
            try
            {
                var baseUrl = GetBaseUrl(organization);
                var url = $"{baseUrl}/_apis/projects/{project}?api-version={ApiVersion}";
                
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                SetAuthHeaders(request, pat);

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Azure DevOps API error: {response.StatusCode} - {errorContent}");
                    throw new Exception($"Failed to get project info: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var projectData = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content, _jsonOptions);

                return new AzureDevOpsProjectInfo
                {
                    Id = projectData["id"].GetString(),
                    Name = projectData["name"].GetString(),
                    Description = projectData.ContainsKey("description") ? projectData["description"].GetString() : "",
                    Url = projectData["url"].GetString(),
                    State = projectData["state"].GetString(),
                    Capabilities = projectData.ContainsKey("capabilities") 
                        ? projectData["capabilities"].EnumerateObject().Select(c => c.Name).ToList()
                        : new List<string>()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting project {project} from Azure DevOps");
                throw;
            }
        }

        /// <summary>
        /// Create a work item in Azure DevOps
        /// Uses JSON Patch format: https://docs.microsoft.com/en-us/rest/api/azure/devops/wit/work-items/create
        /// </summary>
        public async Task<AzureDevOpsWorkItem> CreateWorkItemAsync(
            CreateWorkItemRequest request,
            string organization,
            string project,
            string pat)
        {
            try
            {
                var baseUrl = GetBaseUrl(organization);
                var workItemType = request.WorkItemType ?? "Task";
                var url = $"{baseUrl}/{project}/_apis/wit/workitems/${workItemType}?api-version={ApiVersion}";

                // Build JSON Patch document
                var patchDocument = new List<object>();

                // Required fields
                patchDocument.Add(new
                {
                    op = "add",
                    path = "/fields/System.Title",
                    value = request.Title
                });

                // Optional fields
                if (!string.IsNullOrEmpty(request.Description))
                {
                    patchDocument.Add(new
                    {
                        op = "add",
                        path = "/fields/System.Description",
                        value = request.Description
                    });
                }

                if (!string.IsNullOrEmpty(request.State))
                {
                    patchDocument.Add(new
                    {
                        op = "add",
                        path = "/fields/System.State",
                        value = MapState(request.State)
                    });
                }

                if (!string.IsNullOrEmpty(request.Priority))
                {
                    patchDocument.Add(new
                    {
                        op = "add",
                        path = "/fields/Microsoft.VSTS.Common.Priority",
                        value = MapPriority(request.Priority)
                    });
                }

                if (!string.IsNullOrEmpty(request.AreaPath))
                {
                    patchDocument.Add(new
                    {
                        op = "add",
                        path = "/fields/System.AreaPath",
                        value = request.AreaPath
                    });
                }

                if (!string.IsNullOrEmpty(request.IterationPath))
                {
                    patchDocument.Add(new
                    {
                        op = "add",
                        path = "/fields/System.IterationPath",
                        value = request.IterationPath
                    });
                }

                if (!string.IsNullOrEmpty(request.AssignedTo))
                {
                    patchDocument.Add(new
                    {
                        op = "add",
                        path = "/fields/System.AssignedTo",
                        value = request.AssignedTo
                    });
                }

                // Custom fields
                if (request.CustomFields != null)
                {
                    foreach (var field in request.CustomFields)
                    {
                        patchDocument.Add(new
                        {
                            op = "add",
                            path = $"/fields/{field.Key}",
                            value = field.Value
                        });
                    }
                }

                var json = JsonSerializer.Serialize(patchDocument, _jsonOptions);
                var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json-patch+json")
                };
                SetAuthHeaders(httpRequest, pat);

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Azure DevOps API error creating work item: {response.StatusCode} - {responseContent}");
                    throw new Exception($"Failed to create work item: {response.StatusCode}");
                }

                var workItem = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(responseContent, _jsonOptions);
                
                return ParseWorkItem(workItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating work item in Azure DevOps");
                throw;
            }
        }

        /// <summary>
        /// Get a work item from Azure DevOps
        /// </summary>
        public async Task<AzureDevOpsWorkItem> GetWorkItemAsync(string workItemId, string organization, string pat)
        {
            try
            {
                var baseUrl = GetBaseUrl(organization);
                var url = $"{baseUrl}/_apis/wit/workitems/{workItemId}?api-version={ApiVersion}";

                var request = new HttpRequestMessage(HttpMethod.Get, url);
                SetAuthHeaders(request, pat);

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Azure DevOps API error getting work item: {response.StatusCode} - {errorContent}");
                    throw new Exception($"Failed to get work item: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var workItem = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content, _jsonOptions);

                return ParseWorkItem(workItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting work item {workItemId} from Azure DevOps");
                throw;
            }
        }

        /// <summary>
        /// Update a work item in Azure DevOps
        /// </summary>
        public async Task<AzureDevOpsWorkItem> UpdateWorkItemAsync(
            UpdateWorkItemRequest request,
            string organization,
            string pat)
        {
            try
            {
                var baseUrl = GetBaseUrl(organization);
                var url = $"{baseUrl}/_apis/wit/workitems/{request.WorkItemId}?api-version={ApiVersion}";

                // Build JSON Patch document (only include fields being updated)
                var patchDocument = new List<object>();

                if (!string.IsNullOrEmpty(request.Title))
                {
                    patchDocument.Add(new
                    {
                        op = "replace",
                        path = "/fields/System.Title",
                        value = request.Title
                    });
                }

                if (!string.IsNullOrEmpty(request.Description))
                {
                    patchDocument.Add(new
                    {
                        op = "replace",
                        path = "/fields/System.Description",
                        value = request.Description
                    });
                }

                if (!string.IsNullOrEmpty(request.State))
                {
                    patchDocument.Add(new
                    {
                        op = "replace",
                        path = "/fields/System.State",
                        value = MapState(request.State)
                    });
                }

                if (!string.IsNullOrEmpty(request.Priority))
                {
                    patchDocument.Add(new
                    {
                        op = "replace",
                        path = "/fields/Microsoft.VSTS.Common.Priority",
                        value = MapPriority(request.Priority)
                    });
                }

                if (!string.IsNullOrEmpty(request.AssignedTo))
                {
                    patchDocument.Add(new
                    {
                        op = "replace",
                        path = "/fields/System.AssignedTo",
                        value = request.AssignedTo
                    });
                }

                // Custom fields
                if (request.CustomFields != null)
                {
                    foreach (var field in request.CustomFields)
                    {
                        patchDocument.Add(new
                        {
                            op = "replace",
                            path = $"/fields/{field.Key}",
                            value = field.Value
                        });
                    }
                }

                var json = JsonSerializer.Serialize(patchDocument, _jsonOptions);
                var httpRequest = new HttpRequestMessage(HttpMethod.Patch, url)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json-patch+json")
                };
                SetAuthHeaders(httpRequest, pat);

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Azure DevOps API error updating work item: {response.StatusCode} - {responseContent}");
                    throw new Exception($"Failed to update work item: {response.StatusCode}");
                }

                var workItem = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(responseContent, _jsonOptions);

                return ParseWorkItem(workItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating work item {request.WorkItemId} in Azure DevOps");
                throw;
            }
        }

        /// <summary>
        /// Get available work item types for a project
        /// </summary>
        public async Task<List<WorkItemTypeInfo>> GetWorkItemTypesAsync(
            string organization,
            string project,
            string pat)
        {
            try
            {
                var baseUrl = GetBaseUrl(organization);
                var url = $"{baseUrl}/{project}/_apis/wit/workitemtypes?api-version={ApiVersion}";

                var request = new HttpRequestMessage(HttpMethod.Get, url);
                SetAuthHeaders(request, pat);

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Azure DevOps API error getting work item types: {response.StatusCode} - {errorContent}");
                    return new List<WorkItemTypeInfo>();
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content, _jsonOptions);

                var workItemTypes = new List<WorkItemTypeInfo>();

                if (result.ContainsKey("value") && result["value"].ValueKind == JsonValueKind.Array)
                {
                    foreach (var type in result["value"].EnumerateArray())
                    {
                        workItemTypes.Add(new WorkItemTypeInfo
                        {
                            Name = type.GetProperty("name").GetString(),
                            Description = type.TryGetProperty("description", out var desc) ? desc.GetString() : "",
                            Icon = type.TryGetProperty("icon", out var icon) ? icon.GetProperty("url").GetString() : "",
                            Color = type.TryGetProperty("color", out var color) ? color.GetString() : ""
                        });
                    }
                }

                return workItemTypes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting work item types from Azure DevOps");
                return new List<WorkItemTypeInfo>();
            }
        }

        /// <summary>
        /// Parse work item from Azure DevOps API response
        /// </summary>
        private AzureDevOpsWorkItem ParseWorkItem(Dictionary<string, JsonElement> data)
        {
            var workItem = new AzureDevOpsWorkItem
            {
                Id = data["id"].ToString(),
                Rev = data.ContainsKey("rev") ? data["rev"].ToString() : "1",
                Url = data.ContainsKey("url") ? data["url"].GetString() : "",
                Fields = new Dictionary<string, object>()
            };

            // Parse fields
            if (data.ContainsKey("fields") && data["fields"].ValueKind == JsonValueKind.Object)
            {
                foreach (var field in data["fields"].EnumerateObject())
                {
                    workItem.Fields[field.Name] = field.Value.ToString();
                }
            }

            // Generate web URL
            if (workItem.Url.Contains("dev.azure.com"))
            {
                // Extract organization and project from API URL
                var parts = workItem.Url.Split('/');
                var orgIndex = Array.IndexOf(parts, "dev.azure.com");
                if (orgIndex > 0 && parts.Length > orgIndex + 1)
                {
                    var org = parts[orgIndex + 1];
                    var project = workItem.Fields.ContainsKey("System.TeamProject") 
                        ? workItem.Fields["System.TeamProject"].ToString() 
                        : "";
                    workItem.Url = $"https://dev.azure.com/{org}/{project}/_workitems/edit/{workItem.Id}";
                }
            }

            return workItem;
        }

        /// <summary>
        /// Map internal state to Azure DevOps state
        /// </summary>
        private string MapState(string state)
        {
            return state?.ToLower() switch
            {
                "open" => "New",
                "in-progress" => "Active",
                "pending" => "Resolved",
                "resolved" => "Closed",
                "closed" => "Closed",
                _ => "New"
            };
        }

        /// <summary>
        /// Map internal priority to Azure DevOps priority (1-4)
        /// </summary>
        private int MapPriority(string priority)
        {
            return priority?.ToLower() switch
            {
                "critical" => 1,
                "high" => 1,
                "medium" => 2,
                "low" => 3,
                _ => 2
            };
        }
    }
}
