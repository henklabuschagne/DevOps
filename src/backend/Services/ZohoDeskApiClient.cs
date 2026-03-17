using System;
using System.Collections.Generic;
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
    /// Zoho Desk API Client for making HTTP requests to Zoho Desk REST API
    /// API Documentation: https://desk.zoho.com/DeskAPIDocument
    /// </summary>
    public interface IZohoDeskApiClient
    {
        Task<ZohoOrganizationInfo> GetOrganizationInfoAsync(string orgId, string apiToken, string dataCenter);
        Task<ZohoTicketDto> CreateTicketAsync(CreateZohoTicketRequest request, string apiToken, string orgId, string dataCenter);
        Task<ZohoTicketDto> GetTicketAsync(string ticketId, string apiToken, string orgId, string dataCenter);
        Task<ZohoTicketDto> UpdateTicketAsync(UpdateZohoTicketRequest request, string apiToken, string orgId, string dataCenter);
        Task<List<ZohoDepartment>> GetDepartmentsAsync(string apiToken, string orgId, string dataCenter);
        Task<ZohoCommentDto> AddCommentAsync(string ticketId, string content, bool isPublic, string apiToken, string orgId, string dataCenter);
        Task<List<ZohoCommentDto>> GetCommentsAsync(string ticketId, string apiToken, string orgId, string dataCenter);
    }

    public class ZohoDeskApiClient : IZohoDeskApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ZohoDeskApiClient> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public ZohoDeskApiClient(HttpClient httpClient, ILogger<ZohoDeskApiClient> logger)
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
        /// Get base URL for Zoho Desk API based on data center
        /// </summary>
        private string GetBaseUrl(string dataCenter)
        {
            return dataCenter.ToLower() switch
            {
                "eu" => "https://desk.zoho.eu/api/v1",
                "in" => "https://desk.zoho.in/api/v1",
                "au" => "https://desk.zoho.com.au/api/v1",
                "cn" => "https://desk.zoho.com.cn/api/v1",
                _ => "https://desk.zoho.com/api/v1" // Default to .com
            };
        }

        /// <summary>
        /// Set authorization headers for API request
        /// </summary>
        private void SetAuthHeaders(HttpRequestMessage request, string apiToken, string orgId)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Zoho-oauthtoken", apiToken);
            request.Headers.Add("orgId", orgId);
        }

        /// <summary>
        /// Get organization information from Zoho Desk
        /// </summary>
        public async Task<ZohoOrganizationInfo> GetOrganizationInfoAsync(string orgId, string apiToken, string dataCenter)
        {
            try
            {
                var baseUrl = GetBaseUrl(dataCenter);
                var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/organizations/{orgId}");
                SetAuthHeaders(request, apiToken, orgId);

                var response = await _httpClient.SendAsync(request);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Zoho API error: {response.StatusCode} - {errorContent}");
                    throw new Exception($"Failed to get organization info: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content, _jsonOptions);

                // Parse organization info
                var orgInfo = new ZohoOrganizationInfo
                {
                    OrganizationId = orgId,
                    CompanyName = result.ContainsKey("companyName") ? result["companyName"].GetString() : "",
                    Email = result.ContainsKey("email") ? result["email"].GetString() : "",
                    DataCenter = dataCenter,
                    Departments = new List<ZohoDepartment>()
                };

                // Get departments
                var departments = await GetDepartmentsAsync(apiToken, orgId, dataCenter);
                orgInfo.Departments = departments;

                return orgInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organization info from Zoho");
                throw;
            }
        }

        /// <summary>
        /// Create a new ticket in Zoho Desk
        /// </summary>
        public async Task<ZohoTicketDto> CreateTicketAsync(
            CreateZohoTicketRequest request, 
            string apiToken, 
            string orgId, 
            string dataCenter)
        {
            try
            {
                var baseUrl = GetBaseUrl(dataCenter);
                
                // Build ticket payload
                var ticketPayload = new Dictionary<string, object>
                {
                    { "subject", request.Subject },
                    { "description", request.Description },
                    { "email", request.ContactEmail },
                    { "priority", MapPriority(request.Priority) },
                    { "status", MapStatus(request.Status) }
                };

                if (!string.IsNullOrEmpty(request.DepartmentId))
                {
                    ticketPayload["departmentId"] = request.DepartmentId;
                }

                // Add custom fields if any
                if (request.CustomFields != null && request.CustomFields.Count > 0)
                {
                    foreach (var field in request.CustomFields)
                    {
                        ticketPayload[field.Key] = field.Value;
                    }
                }

                var json = JsonSerializer.Serialize(ticketPayload, _jsonOptions);
                var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/tickets")
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
                SetAuthHeaders(httpRequest, apiToken, orgId);

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Zoho API error creating ticket: {response.StatusCode} - {responseContent}");
                    throw new Exception($"Failed to create ticket in Zoho: {response.StatusCode}");
                }

                var result = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(responseContent, _jsonOptions);
                
                return ParseZohoTicket(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ticket in Zoho");
                throw;
            }
        }

        /// <summary>
        /// Get a ticket from Zoho Desk by ID
        /// </summary>
        public async Task<ZohoTicketDto> GetTicketAsync(
            string ticketId, 
            string apiToken, 
            string orgId, 
            string dataCenter)
        {
            try
            {
                var baseUrl = GetBaseUrl(dataCenter);
                var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/tickets/{ticketId}");
                SetAuthHeaders(request, apiToken, orgId);

                var response = await _httpClient.SendAsync(request);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Zoho API error getting ticket: {response.StatusCode} - {errorContent}");
                    throw new Exception($"Failed to get ticket from Zoho: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content, _jsonOptions);

                return ParseZohoTicket(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting ticket {ticketId} from Zoho");
                throw;
            }
        }

        /// <summary>
        /// Update a ticket in Zoho Desk
        /// </summary>
        public async Task<ZohoTicketDto> UpdateTicketAsync(
            UpdateZohoTicketRequest request, 
            string apiToken, 
            string orgId, 
            string dataCenter)
        {
            try
            {
                var baseUrl = GetBaseUrl(dataCenter);
                
                // Build update payload (only include fields that are being updated)
                var updatePayload = new Dictionary<string, object>();

                if (!string.IsNullOrEmpty(request.Subject))
                    updatePayload["subject"] = request.Subject;
                    
                if (!string.IsNullOrEmpty(request.Description))
                    updatePayload["description"] = request.Description;
                    
                if (!string.IsNullOrEmpty(request.Priority))
                    updatePayload["priority"] = MapPriority(request.Priority);
                    
                if (!string.IsNullOrEmpty(request.Status))
                    updatePayload["status"] = MapStatus(request.Status);

                // Add custom fields if any
                if (request.CustomFields != null && request.CustomFields.Count > 0)
                {
                    foreach (var field in request.CustomFields)
                    {
                        updatePayload[field.Key] = field.Value;
                    }
                }

                var json = JsonSerializer.Serialize(updatePayload, _jsonOptions);
                var httpRequest = new HttpRequestMessage(HttpMethod.Patch, $"{baseUrl}/tickets/{request.ZohoTicketId}")
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
                SetAuthHeaders(httpRequest, apiToken, orgId);

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Zoho API error updating ticket: {response.StatusCode} - {responseContent}");
                    throw new Exception($"Failed to update ticket in Zoho: {response.StatusCode}");
                }

                var result = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(responseContent, _jsonOptions);
                
                return ParseZohoTicket(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating ticket {request.ZohoTicketId} in Zoho");
                throw;
            }
        }

        /// <summary>
        /// Get all departments from Zoho Desk
        /// </summary>
        public async Task<List<ZohoDepartment>> GetDepartmentsAsync(
            string apiToken, 
            string orgId, 
            string dataCenter)
        {
            try
            {
                var baseUrl = GetBaseUrl(dataCenter);
                var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/departments");
                SetAuthHeaders(request, apiToken, orgId);

                var response = await _httpClient.SendAsync(request);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Zoho API error getting departments: {response.StatusCode} - {errorContent}");
                    return new List<ZohoDepartment>(); // Return empty list on error
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content, _jsonOptions);

                var departments = new List<ZohoDepartment>();
                
                if (result.ContainsKey("data") && result["data"].ValueKind == JsonValueKind.Array)
                {
                    foreach (var dept in result["data"].EnumerateArray())
                    {
                        departments.Add(new ZohoDepartment
                        {
                            Id = dept.GetProperty("id").GetString(),
                            Name = dept.GetProperty("name").GetString(),
                            Description = dept.TryGetProperty("description", out var desc) ? desc.GetString() : "",
                            IsDefault = dept.TryGetProperty("isDefault", out var isDefault) && isDefault.GetBoolean()
                        });
                    }
                }

                return departments;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting departments from Zoho");
                return new List<ZohoDepartment>();
            }
        }

        /// <summary>
        /// Add a comment to a ticket in Zoho Desk
        /// </summary>
        public async Task<ZohoCommentDto> AddCommentAsync(
            string ticketId, 
            string content, 
            bool isPublic, 
            string apiToken, 
            string orgId, 
            string dataCenter)
        {
            try
            {
                var baseUrl = GetBaseUrl(dataCenter);
                
                var commentPayload = new Dictionary<string, object>
                {
                    { "content", content },
                    { "isPublic", isPublic }
                };

                var json = JsonSerializer.Serialize(commentPayload, _jsonOptions);
                var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/tickets/{ticketId}/comments")
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
                SetAuthHeaders(httpRequest, apiToken, orgId);

                var response = await _httpClient.SendAsync(httpRequest);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Zoho API error adding comment: {response.StatusCode} - {responseContent}");
                    throw new Exception($"Failed to add comment to Zoho ticket: {response.StatusCode}");
                }

                var result = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(responseContent, _jsonOptions);
                
                return new ZohoCommentDto
                {
                    Id = result.GetProperty("id").GetString(),
                    Content = content,
                    IsPublic = isPublic,
                    CreatedTime = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error adding comment to ticket {ticketId} in Zoho");
                throw;
            }
        }

        /// <summary>
        /// Get comments for a ticket from Zoho Desk
        /// </summary>
        public async Task<List<ZohoCommentDto>> GetCommentsAsync(
            string ticketId, 
            string apiToken, 
            string orgId, 
            string dataCenter)
        {
            try
            {
                var baseUrl = GetBaseUrl(dataCenter);
                var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/tickets/{ticketId}/comments");
                SetAuthHeaders(request, apiToken, orgId);

                var response = await _httpClient.SendAsync(request);
                
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Zoho API error getting comments: {response.StatusCode} - {errorContent}");
                    return new List<ZohoCommentDto>();
                }

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content, _jsonOptions);

                var comments = new List<ZohoCommentDto>();
                
                if (result.ContainsKey("data") && result["data"].ValueKind == JsonValueKind.Array)
                {
                    foreach (var comment in result["data"].EnumerateArray())
                    {
                        comments.Add(new ZohoCommentDto
                        {
                            Id = comment.GetProperty("id").GetString(),
                            Content = comment.GetProperty("content").GetString(),
                            IsPublic = comment.TryGetProperty("isPublic", out var isPublic) && isPublic.GetBoolean(),
                            CreatedTime = comment.TryGetProperty("createdTime", out var created) 
                                ? DateTime.Parse(created.GetString()) 
                                : DateTime.UtcNow
                        });
                    }
                }

                return comments;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting comments for ticket {ticketId} from Zoho");
                return new List<ZohoCommentDto>();
            }
        }

        /// <summary>
        /// Parse Zoho ticket from JSON response
        /// </summary>
        private ZohoTicketDto ParseZohoTicket(Dictionary<string, JsonElement> data)
        {
            var ticket = new ZohoTicketDto
            {
                Id = data.GetProperty("id").GetString(),
                TicketNumber = data.GetProperty("ticketNumber").GetString(),
                Subject = data.GetProperty("subject").GetString(),
                Status = data.TryGetProperty("status", out var status) ? status.GetString() : "",
                Priority = data.TryGetProperty("priority", out var priority) ? priority.GetString() : "",
                DepartmentId = data.TryGetProperty("departmentId", out var deptId) ? deptId.GetString() : "",
                CreatedTime = data.TryGetProperty("createdTime", out var created) 
                    ? DateTime.Parse(created.GetString()) 
                    : DateTime.UtcNow,
                ModifiedTime = data.TryGetProperty("modifiedTime", out var modified) 
                    ? DateTime.Parse(modified.GetString()) 
                    : DateTime.UtcNow,
                WebUrl = data.TryGetProperty("webUrl", out var url) ? url.GetString() : ""
            };

            // Parse description
            if (data.TryGetProperty("description", out var description))
            {
                ticket.Description = description.GetString();
            }

            // Parse custom fields
            ticket.CustomFields = new Dictionary<string, object>();
            foreach (var prop in data)
            {
                if (!IsStandardField(prop.Key))
                {
                    ticket.CustomFields[prop.Key] = prop.Value.ToString();
                }
            }

            return ticket;
        }

        /// <summary>
        /// Check if a field is a standard Zoho field
        /// </summary>
        private bool IsStandardField(string fieldName)
        {
            var standardFields = new[] { 
                "id", "ticketNumber", "subject", "description", "status", "priority",
                "departmentId", "createdTime", "modifiedTime", "webUrl", "contact",
                "assignee", "channel", "customerResponseTime", "productId"
            };
            return Array.Exists(standardFields, f => f.Equals(fieldName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Map internal priority to Zoho priority
        /// </summary>
        private string MapPriority(string priority)
        {
            return priority?.ToLower() switch
            {
                "critical" => "High",
                "high" => "High",
                "medium" => "Medium",
                "low" => "Low",
                _ => "Medium"
            };
        }

        /// <summary>
        /// Map internal status to Zoho status
        /// </summary>
        private string MapStatus(string status)
        {
            return status?.ToLower() switch
            {
                "open" => "Open",
                "in-progress" => "In Progress",
                "pending" => "On Hold",
                "resolved" => "Closed",
                "closed" => "Closed",
                _ => "Open"
            };
        }
    }
}
