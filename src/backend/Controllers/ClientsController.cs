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
    public class ClientsController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;
        private readonly IUserRepository _userRepository;

        public ClientsController(
            IClientRepository clientRepository,
            IUserRepository userRepository)
        {
            _clientRepository = clientRepository;
            _userRepository = userRepository;
        }

        // GET: api/clients
        [HttpGet]
        public async Task<IActionResult> GetClients([FromQuery] GetClientsRequestDTO request)
        {
            try
            {
                var (clients, totalCount) = await _clientRepository.GetAllClientsAsync(request);

                var clientDTOs = clients.Select(c => new ClientResponseDTO
                {
                    ClientId = c.ClientId,
                    ClientName = c.ClientName,
                    ClientCode = c.ClientCode,
                    ContactPerson = c.ContactPerson,
                    ContactEmail = c.ContactEmail,
                    ContactPhone = c.ContactPhone,
                    Address = c.Address,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    CreatedByUsername = c.CreatedByUsername,
                    UpdatedByUsername = c.UpdatedByUsername
                }).ToList();

                var response = new PaginatedClientsResponseDTO
                {
                    Clients = clientDTOs,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

                return Ok(ApiResponse<PaginatedClientsResponseDTO>.SuccessResponse(response));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving clients", ex.Message));
            }
        }

        // GET: api/clients/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClient(int id)
        {
            try
            {
                var client = await _clientRepository.GetClientByIdAsync(id);
                if (client == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Client not found"));
                }

                var clientDTO = new ClientResponseDTO
                {
                    ClientId = client.ClientId,
                    ClientName = client.ClientName,
                    ClientCode = client.ClientCode,
                    ContactPerson = client.ContactPerson,
                    ContactEmail = client.ContactEmail,
                    ContactPhone = client.ContactPhone,
                    Address = client.Address,
                    Description = client.Description,
                    IsActive = client.IsActive,
                    CreatedAt = client.CreatedAt,
                    UpdatedAt = client.UpdatedAt,
                    CreatedByUsername = client.CreatedByUsername,
                    UpdatedByUsername = client.UpdatedByUsername
                };

                return Ok(ApiResponse<ClientResponseDTO>.SuccessResponse(clientDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving client", ex.Message));
            }
        }

        // GET: api/clients/code/{code}
        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetClientByCode(string code)
        {
            try
            {
                var client = await _clientRepository.GetClientByCodeAsync(code);
                if (client == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Client not found"));
                }

                var clientDTO = new ClientResponseDTO
                {
                    ClientId = client.ClientId,
                    ClientName = client.ClientName,
                    ClientCode = client.ClientCode,
                    ContactPerson = client.ContactPerson,
                    ContactEmail = client.ContactEmail,
                    ContactPhone = client.ContactPhone,
                    Address = client.Address,
                    Description = client.Description,
                    IsActive = client.IsActive,
                    CreatedAt = client.CreatedAt,
                    UpdatedAt = client.UpdatedAt
                };

                return Ok(ApiResponse<ClientResponseDTO>.SuccessResponse(clientDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving client", ex.Message));
            }
        }

        // POST: api/clients
        [HttpPost]
        [Authorize(Roles = "admin,delivery")]
        public async Task<IActionResult> CreateClient([FromBody] CreateClientRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                // Check if client code already exists
                var codeExists = await _clientRepository.CheckClientCodeExistsAsync(request.ClientCode);
                if (codeExists)
                {
                    return BadRequest(ApiResponse.ErrorResponse("Client code already exists"));
                }

                var currentUserId = GetCurrentUserId();
                var client = await _clientRepository.CreateClientAsync(request, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "CLIENT_CREATED",
                    "Client",
                    client.ClientId.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var clientDTO = new ClientResponseDTO
                {
                    ClientId = client.ClientId,
                    ClientName = client.ClientName,
                    ClientCode = client.ClientCode,
                    ContactPerson = client.ContactPerson,
                    ContactEmail = client.ContactEmail,
                    ContactPhone = client.ContactPhone,
                    Address = client.Address,
                    Description = client.Description,
                    IsActive = client.IsActive,
                    CreatedAt = client.CreatedAt,
                    UpdatedAt = client.UpdatedAt
                };

                return CreatedAtAction(nameof(GetClient), new { id = client.ClientId }, 
                    ApiResponse<ClientResponseDTO>.SuccessResponse(clientDTO, "Client created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating client", ex.Message));
            }
        }

        // PUT: api/clients/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "admin,delivery")]
        public async Task<IActionResult> UpdateClient(int id, [FromBody] UpdateClientRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                // Check if client code is being changed and if it already exists
                if (!string.IsNullOrEmpty(request.ClientCode))
                {
                    var codeExists = await _clientRepository.CheckClientCodeExistsAsync(request.ClientCode, id);
                    if (codeExists)
                    {
                        return BadRequest(ApiResponse.ErrorResponse("Client code already exists"));
                    }
                }

                var currentUserId = GetCurrentUserId();
                var updatedClient = await _clientRepository.UpdateClientAsync(id, request, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "CLIENT_UPDATED",
                    "Client",
                    id.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var clientDTO = new ClientResponseDTO
                {
                    ClientId = updatedClient.ClientId,
                    ClientName = updatedClient.ClientName,
                    ClientCode = updatedClient.ClientCode,
                    ContactPerson = updatedClient.ContactPerson,
                    ContactEmail = updatedClient.ContactEmail,
                    ContactPhone = updatedClient.ContactPhone,
                    Address = updatedClient.Address,
                    Description = updatedClient.Description,
                    IsActive = updatedClient.IsActive,
                    CreatedAt = updatedClient.CreatedAt,
                    UpdatedAt = updatedClient.UpdatedAt
                };

                return Ok(ApiResponse<ClientResponseDTO>.SuccessResponse(clientDTO, "Client updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating client", ex.Message));
            }
        }

        // DELETE: api/clients/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                await _clientRepository.DeleteClientAsync(id, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "CLIENT_DELETED",
                    "Client",
                    id.ToString(),
                    null,
                    null,
                    ipAddress
                );

                return Ok(ApiResponse.Success("Client deactivated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error deleting client", ex.Message));
            }
        }

        // POST: api/clients/{id}/restore
        [HttpPost("{id}/restore")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> RestoreClient(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                await _clientRepository.RestoreClientAsync(id, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "CLIENT_RESTORED",
                    "Client",
                    id.ToString(),
                    null,
                    null,
                    ipAddress
                );

                return Ok(ApiResponse.Success("Client activated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error restoring client", ex.Message));
            }
        }

        // GET: api/clients/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveClients()
        {
            try
            {
                var clients = await _clientRepository.GetActiveClientsAsync();
                return Ok(ApiResponse<List<ActiveClientDTO>>.SuccessResponse(clients));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving active clients", ex.Message));
            }
        }

        // GET: api/clients/statistics
        [HttpGet("statistics")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetClientStatistics()
        {
            try
            {
                var stats = await _clientRepository.GetClientStatisticsAsync();
                return Ok(ApiResponse<ClientStatisticsDTO>.SuccessResponse(stats));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving statistics", ex.Message));
            }
        }

        // GET: api/clients/check-code
        [HttpGet("check-code")]
        [Authorize(Roles = "admin,delivery")]
        public async Task<IActionResult> CheckClientCode([FromQuery] CheckClientCodeRequestDTO request)
        {
            try
            {
                var exists = await _clientRepository.CheckClientCodeExistsAsync(request.ClientCode, request.ExcludeClientId);
                var response = new CheckClientCodeResponseDTO
                {
                    IsAvailable = !exists,
                    Message = exists ? "Client code already in use" : "Client code available"
                };
                return Ok(ApiResponse<CheckClientCodeResponseDTO>.SuccessResponse(response));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error checking client code", ex.Message));
            }
        }

        // POST: api/clients/bulk-status
        [HttpPost("bulk-status")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> BulkUpdateStatus([FromBody] BulkUpdateClientStatusRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var updatedCount = await _clientRepository.BulkUpdateClientStatusAsync(
                    request.ClientIds, 
                    request.IsActive, 
                    currentUserId
                );

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "BULK_CLIENT_STATUS_UPDATE",
                    "Client",
                    string.Join(",", request.ClientIds),
                    null,
                    $"Set IsActive to {request.IsActive}",
                    ipAddress
                );

                return Ok(ApiResponse<object>.SuccessResponse(
                    new { UpdatedCount = updatedCount },
                    $"{updatedCount} clients updated successfully"
                ));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating clients", ex.Message));
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }
    }
}
