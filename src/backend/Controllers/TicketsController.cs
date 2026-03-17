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
    public class TicketsController : ControllerBase
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IUserRepository _userRepository;

        public TicketsController(
            ITicketRepository ticketRepository,
            IUserRepository userRepository)
        {
            _ticketRepository = ticketRepository;
            _userRepository = userRepository;
        }

        // GET: api/tickets
        [HttpGet]
        public async Task<IActionResult> GetTickets([FromQuery] GetTicketsRequestDTO request)
        {
            try
            {
                var (tickets, totalCount) = await _ticketRepository.GetAllTicketsAsync(request);

                var ticketDTOs = tickets.Select(t => MapToTicketResponseDTO(t)).ToList();

                var response = new PaginatedTicketsResponseDTO
                {
                    Tickets = ticketDTOs,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };

                return Ok(ApiResponse<PaginatedTicketsResponseDTO>.SuccessResponse(response));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving tickets", ex.Message));
            }
        }

        // GET: api/tickets/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicket(int id)
        {
            try
            {
                var ticket = await _ticketRepository.GetTicketByIdAsync(id);
                if (ticket == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Ticket not found"));
                }

                var ticketDTO = MapToTicketResponseDTO(ticket);
                return Ok(ApiResponse<TicketResponseDTO>.SuccessResponse(ticketDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving ticket", ex.Message));
            }
        }

        // GET: api/tickets/number/{number}
        [HttpGet("number/{number}")]
        public async Task<IActionResult> GetTicketByNumber(string number)
        {
            try
            {
                var ticket = await _ticketRepository.GetTicketByNumberAsync(number);
                if (ticket == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Ticket not found"));
                }

                var ticketDTO = MapToTicketResponseDTO(ticket);
                return Ok(ApiResponse<TicketResponseDTO>.SuccessResponse(ticketDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving ticket", ex.Message));
            }
        }

        // POST: api/tickets
        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var ticket = await _ticketRepository.CreateTicketAsync(request, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "TICKET_CREATED",
                    "Ticket",
                    ticket.TicketId.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var ticketDTO = MapToTicketResponseDTO(ticket);

                return CreatedAtAction(nameof(GetTicket), new { id = ticket.TicketId }, 
                    ApiResponse<TicketResponseDTO>.SuccessResponse(ticketDTO, "Ticket created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating ticket", ex.Message));
            }
        }

        // PUT: api/tickets/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTicket(int id, [FromBody] UpdateTicketRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var updatedTicket = await _ticketRepository.UpdateTicketAsync(id, request, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "TICKET_UPDATED",
                    "Ticket",
                    id.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var ticketDTO = MapToTicketResponseDTO(updatedTicket);
                return Ok(ApiResponse<TicketResponseDTO>.SuccessResponse(ticketDTO, "Ticket updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating ticket", ex.Message));
            }
        }

        // POST: api/tickets/{id}/assign
        [HttpPost("{id}/assign")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> AssignTicket(int id, [FromBody] AssignTicketRequestDTO request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                
                int? assignToUserId = request.UserId;
                if (request.AutoAssign)
                {
                    assignToUserId = null; // Will auto-assign to next DevOps user
                }

                var updatedTicket = await _ticketRepository.AssignTicketAsync(id, assignToUserId, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "TICKET_ASSIGNED",
                    "Ticket",
                    id.ToString(),
                    null,
                    $"Assigned to user {updatedTicket.AssignedToUserId}",
                    ipAddress
                );

                var ticketDTO = MapToTicketResponseDTO(updatedTicket);
                return Ok(ApiResponse<TicketResponseDTO>.SuccessResponse(ticketDTO, "Ticket assigned successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error assigning ticket", ex.Message));
            }
        }

        // GET: api/tickets/{id}/comments
        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetTicketComments(int id)
        {
            try
            {
                var comments = await _ticketRepository.GetTicketCommentsAsync(id);
                
                var commentDTOs = comments.Select(c => new TicketCommentDTO
                {
                    CommentId = c.CommentId,
                    TicketId = c.TicketId,
                    UserId = c.UserId,
                    Username = c.Username,
                    FullName = c.FullName,
                    Comment = c.Comment,
                    IsInternal = c.IsInternal,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                }).ToList();

                return Ok(ApiResponse<List<TicketCommentDTO>>.SuccessResponse(commentDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving comments", ex.Message));
            }
        }

        // POST: api/tickets/{id}/comments
        [HttpPost("{id}/comments")]
        public async Task<IActionResult> AddTicketComment(int id, [FromBody] AddTicketCommentRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var comment = await _ticketRepository.AddTicketCommentAsync(id, request, currentUserId);

                var commentDTO = new TicketCommentDTO
                {
                    CommentId = comment.CommentId,
                    TicketId = comment.TicketId,
                    UserId = comment.UserId,
                    Username = comment.Username,
                    FullName = comment.FullName,
                    Comment = comment.Comment,
                    IsInternal = comment.IsInternal,
                    CreatedAt = comment.CreatedAt,
                    UpdatedAt = comment.UpdatedAt
                };

                return Ok(ApiResponse<TicketCommentDTO>.SuccessResponse(commentDTO, "Comment added successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error adding comment", ex.Message));
            }
        }

        // GET: api/tickets/{id}/history
        [HttpGet("{id}/history")]
        public async Task<IActionResult> GetTicketHistory(int id)
        {
            try
            {
                var history = await _ticketRepository.GetTicketHistoryAsync(id);
                
                var historyDTOs = history.Select(h => new TicketHistoryDTO
                {
                    HistoryId = h.HistoryId,
                    TicketId = h.TicketId,
                    UserId = h.UserId,
                    Username = h.Username,
                    FullName = h.FullName,
                    Action = h.Action,
                    FieldName = h.FieldName,
                    OldValue = h.OldValue,
                    NewValue = h.NewValue,
                    Notes = h.Notes,
                    CreatedAt = h.CreatedAt
                }).ToList();

                return Ok(ApiResponse<List<TicketHistoryDTO>>.SuccessResponse(historyDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving history", ex.Message));
            }
        }

        // GET: api/tickets/statistics
        [HttpGet("statistics")]
        public async Task<IActionResult> GetTicketStatistics()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();
                
                var stats = await _ticketRepository.GetTicketStatisticsAsync(currentUserId, userRole);
                return Ok(ApiResponse<TicketStatisticsDTO>.SuccessResponse(stats));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving statistics", ex.Message));
            }
        }

        // GET: api/tickets/next-devops-user
        [HttpGet("next-devops-user")]
        [Authorize(Roles = "admin,delivery")]
        public async Task<IActionResult> GetNextDevOpsUser()
        {
            try
            {
                var nextUser = await _ticketRepository.GetNextDevOpsUserAsync();
                if (nextUser == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("No available DevOps users found"));
                }

                return Ok(ApiResponse<NextDevOpsUserDTO>.SuccessResponse(nextUser));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving next DevOps user", ex.Message));
            }
        }

        // POST: api/tickets/bulk-status
        [HttpPost("bulk-status")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> BulkUpdateStatus([FromBody] BulkUpdateTicketStatusRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var updatedCount = await _ticketRepository.BulkUpdateTicketStatusAsync(
                    request.TicketIds, 
                    request.Status, 
                    currentUserId
                );

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "BULK_TICKET_STATUS_UPDATE",
                    "Ticket",
                    string.Join(",", request.TicketIds),
                    null,
                    $"Set status to {request.Status}",
                    ipAddress
                );

                return Ok(ApiResponse<object>.SuccessResponse(
                    new { UpdatedCount = updatedCount },
                    $"{updatedCount} tickets updated successfully"
                ));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating tickets", ex.Message));
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        private string GetCurrentUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value ?? "delivery";
        }

        private TicketResponseDTO MapToTicketResponseDTO(Models.Ticket ticket)
        {
            return new TicketResponseDTO
            {
                TicketId = ticket.TicketId,
                TicketNumber = ticket.TicketNumber,
                Title = ticket.Title,
                Description = ticket.Description,
                TicketTypeId = ticket.TicketTypeId,
                ClientId = ticket.ClientId,
                ClientName = ticket.ClientName,
                ClientCode = ticket.ClientCode,
                Priority = ticket.Priority,
                Status = ticket.Status,
                AssignedToUserId = ticket.AssignedToUserId,
                AssignedToUsername = ticket.AssignedToUsername,
                AssignedToFullName = ticket.AssignedToFullName,
                AssignedToEmail = ticket.AssignedToEmail,
                CreatedByUserId = ticket.CreatedByUserId,
                CreatedByUsername = ticket.CreatedByUsername,
                CreatedByFullName = ticket.CreatedByFullName,
                CreatedByEmail = ticket.CreatedByEmail,
                ZohoDeskTicketId = ticket.ZohoDeskTicketId,
                CustomFields = ticket.CustomFields,
                EstimatedHours = ticket.EstimatedHours,
                ActualHours = ticket.ActualHours,
                DueDate = ticket.DueDate,
                ResolvedAt = ticket.ResolvedAt,
                ClosedAt = ticket.ClosedAt,
                CreatedAt = ticket.CreatedAt,
                UpdatedAt = ticket.UpdatedAt,
                CommentCount = ticket.CommentCount,
                AttachmentCount = ticket.AttachmentCount
            };
        }
    }
}
