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
    public class TicketTypesController : ControllerBase
    {
        private readonly ITicketTypeRepository _ticketTypeRepository;
        private readonly IUserRepository _userRepository;

        public TicketTypesController(
            ITicketTypeRepository ticketTypeRepository,
            IUserRepository userRepository)
        {
            _ticketTypeRepository = ticketTypeRepository;
            _userRepository = userRepository;
        }

        // GET: api/tickettypes
        [HttpGet]
        public async Task<IActionResult> GetTicketTypes([FromQuery] bool includeInactive = false)
        {
            try
            {
                var ticketTypes = await _ticketTypeRepository.GetAllTicketTypesAsync(includeInactive);

                var typeDTOs = ticketTypes.Select(MapToTicketTypeResponseDTO).ToList();

                return Ok(ApiResponse<List<TicketTypeResponseDTO>>.SuccessResponse(typeDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving ticket types", ex.Message));
            }
        }

        // GET: api/tickettypes/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveTicketTypes()
        {
            try
            {
                var activeTypes = await _ticketTypeRepository.GetActiveTicketTypesAsync();

                var typeDTOs = activeTypes.Select(t => new ActiveTicketTypeDTO
                {
                    TicketTypeId = t.TicketTypeId,
                    TypeName = t.TypeName,
                    TypeCode = t.TypeCode,
                    Description = t.Description,
                    Category = t.Category,
                    Icon = t.Icon,
                    Color = t.Color,
                    DefaultPriority = t.DefaultPriority,
                    EstimatedResolutionHours = t.EstimatedResolutionHours,
                    DisplayOrder = t.DisplayOrder
                }).ToList();

                return Ok(ApiResponse<List<ActiveTicketTypeDTO>>.SuccessResponse(typeDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving active ticket types", ex.Message));
            }
        }

        // GET: api/tickettypes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketType(int id)
        {
            try
            {
                var ticketType = await _ticketTypeRepository.GetTicketTypeByIdAsync(id);
                if (ticketType == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Ticket type not found"));
                }

                var typeDTO = MapToTicketTypeResponseDTO(ticketType);
                return Ok(ApiResponse<TicketTypeResponseDTO>.SuccessResponse(typeDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving ticket type", ex.Message));
            }
        }

        // POST: api/tickettypes/check-code
        [HttpPost("check-code")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> CheckTypeCode([FromBody] CheckTypeCodeRequestDTO request)
        {
            try
            {
                var exists = await _ticketTypeRepository.CheckTypeCodeExistsAsync(request.TypeCode, request.ExcludeTypeId);
                return Ok(ApiResponse<object>.SuccessResponse(new { exists }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error checking type code", ex.Message));
            }
        }

        // POST: api/tickettypes
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> CreateTicketType([FromBody] CreateTicketTypeRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var ticketType = await _ticketTypeRepository.CreateTicketTypeAsync(request, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "TICKET_TYPE_CREATED",
                    "TicketType",
                    ticketType.TicketTypeId.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var typeDTO = MapToTicketTypeResponseDTO(ticketType);

                return CreatedAtAction(nameof(GetTicketType), new { id = ticketType.TicketTypeId }, 
                    ApiResponse<TicketTypeResponseDTO>.SuccessResponse(typeDTO, "Ticket type created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating ticket type", ex.Message));
            }
        }

        // PUT: api/tickettypes/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateTicketType(int id, [FromBody] UpdateTicketTypeRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var updatedType = await _ticketTypeRepository.UpdateTicketTypeAsync(id, request);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "TICKET_TYPE_UPDATED",
                    "TicketType",
                    id.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var typeDTO = MapToTicketTypeResponseDTO(updatedType);
                return Ok(ApiResponse<TicketTypeResponseDTO>.SuccessResponse(typeDTO, "Ticket type updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating ticket type", ex.Message));
            }
        }

        // DELETE: api/tickettypes/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteTicketType(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var success = await _ticketTypeRepository.DeleteTicketTypeAsync(id);

                if (success)
                {
                    // Create audit log
                    var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                    await _userRepository.CreateAuditLogAsync(
                        currentUserId,
                        "TICKET_TYPE_DELETED",
                        "TicketType",
                        id.ToString(),
                        null,
                        null,
                        ipAddress
                    );

                    return Ok(ApiResponse<object>.SuccessResponse(null, "Ticket type deleted successfully"));
                }
                else
                {
                    return NotFound(ApiResponse.ErrorResponse("Ticket type not found"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error deleting ticket type", ex.Message));
            }
        }

        // GET: api/tickettypes/{id}/fields
        [HttpGet("{id}/fields")]
        public async Task<IActionResult> GetTicketTypeFields(int id)
        {
            try
            {
                var fields = await _ticketTypeRepository.GetTicketTypeFieldsAsync(id);

                var fieldDTOs = fields.Select(f => new TicketTypeFieldDTO
                {
                    FieldId = f.FieldId,
                    TicketTypeId = f.TicketTypeId,
                    FieldName = f.FieldName,
                    FieldLabel = f.FieldLabel,
                    FieldType = f.FieldType,
                    FieldOptions = f.FieldOptions,
                    IsRequired = f.IsRequired,
                    ValidationRules = f.ValidationRules,
                    DefaultValue = f.DefaultValue,
                    Placeholder = f.Placeholder,
                    HelpText = f.HelpText,
                    DisplayOrder = f.DisplayOrder,
                    IsActive = f.IsActive,
                    CreatedAt = f.CreatedAt
                }).ToList();

                return Ok(ApiResponse<List<TicketTypeFieldDTO>>.SuccessResponse(fieldDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving ticket type fields", ex.Message));
            }
        }

        // POST: api/tickettypes/{id}/fields
        [HttpPost("{id}/fields")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> AddTicketTypeField(int id, [FromBody] AddTicketTypeFieldRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var field = await _ticketTypeRepository.AddTicketTypeFieldAsync(id, request);

                var fieldDTO = new TicketTypeFieldDTO
                {
                    FieldId = field.FieldId,
                    TicketTypeId = field.TicketTypeId,
                    FieldName = field.FieldName,
                    FieldLabel = field.FieldLabel,
                    FieldType = field.FieldType,
                    FieldOptions = field.FieldOptions,
                    IsRequired = field.IsRequired,
                    ValidationRules = field.ValidationRules,
                    DefaultValue = field.DefaultValue,
                    Placeholder = field.Placeholder,
                    HelpText = field.HelpText,
                    DisplayOrder = field.DisplayOrder,
                    IsActive = field.IsActive,
                    CreatedAt = field.CreatedAt
                };

                return Ok(ApiResponse<TicketTypeFieldDTO>.SuccessResponse(fieldDTO, "Field added successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error adding field", ex.Message));
            }
        }

        // POST: api/tickettypes/suggest
        [HttpPost("suggest")]
        public async Task<IActionResult> SuggestTicketType([FromBody] SuggestTicketTypeRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var suggestions = await _ticketTypeRepository.SuggestTicketTypeAsync(
                    request.TicketTitle, 
                    request.TicketDescription
                );

                var suggestionDTOs = suggestions.Select(s => new TicketTypeSuggestionDTO
                {
                    TicketTypeId = s.TicketTypeId,
                    TypeName = s.TypeName,
                    TypeCode = s.TypeCode,
                    Category = s.Category,
                    Icon = s.Icon,
                    Color = s.Color,
                    Confidence = s.Confidence
                }).ToList();

                return Ok(ApiResponse<List<TicketTypeSuggestionDTO>>.SuccessResponse(suggestionDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error suggesting ticket type", ex.Message));
            }
        }

        // POST: api/tickettypes/log-categorization
        [HttpPost("log-categorization")]
        public async Task<IActionResult> LogCategorization([FromBody] LogCategorizationRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                await _ticketTypeRepository.LogTicketCategorizationAsync(request);
                return Ok(ApiResponse<object>.SuccessResponse(null, "Categorization logged successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error logging categorization", ex.Message));
            }
        }

        // GET: api/tickettypes/statistics
        [HttpGet("statistics")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> GetTicketTypeStatistics()
        {
            try
            {
                var statistics = await _ticketTypeRepository.GetTicketTypeStatisticsAsync();

                var statsDTOs = statistics.Select(s => new TicketTypeStatisticsDTO
                {
                    TicketTypeId = s.TicketTypeId,
                    TypeName = s.TypeName,
                    TypeCode = s.TypeCode,
                    Category = s.Category,
                    Color = s.Color,
                    TotalTickets = s.TotalTickets,
                    ActiveTickets = s.ActiveTickets,
                    ResolvedTickets = s.ResolvedTickets,
                    ClosedTickets = s.ClosedTickets,
                    AvgResolutionHours = s.AvgResolutionHours
                }).ToList();

                return Ok(ApiResponse<List<TicketTypeStatisticsDTO>>.SuccessResponse(statsDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving statistics", ex.Message));
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        private TicketTypeResponseDTO MapToTicketTypeResponseDTO(Models.TicketType ticketType)
        {
            return new TicketTypeResponseDTO
            {
                TicketTypeId = ticketType.TicketTypeId,
                TypeName = ticketType.TypeName,
                TypeCode = ticketType.TypeCode,
                Description = ticketType.Description,
                Category = ticketType.Category,
                Icon = ticketType.Icon,
                Color = ticketType.Color,
                IsActive = ticketType.IsActive,
                RequiresApproval = ticketType.RequiresApproval,
                DefaultPriority = ticketType.DefaultPriority,
                DefaultAssignmentMethod = ticketType.DefaultAssignmentMethod,
                EstimatedResolutionHours = ticketType.EstimatedResolutionHours,
                SLAResponseHours = ticketType.SLAResponseHours,
                SLAResolutionHours = ticketType.SLAResolutionHours,
                CustomFieldsSchema = ticketType.CustomFieldsSchema,
                WorkflowSteps = ticketType.WorkflowSteps,
                AutoCategorizeKeywords = ticketType.AutoCategorizeKeywords,
                NotificationTemplateId = ticketType.NotificationTemplateId,
                DisplayOrder = ticketType.DisplayOrder,
                CreatedByUserId = ticketType.CreatedByUserId,
                CreatedByUsername = ticketType.CreatedByUsername,
                CreatedByFullName = ticketType.CreatedByFullName,
                CreatedAt = ticketType.CreatedAt,
                UpdatedAt = ticketType.UpdatedAt,
                TicketCount = ticketType.TicketCount
            };
        }
    }
}
