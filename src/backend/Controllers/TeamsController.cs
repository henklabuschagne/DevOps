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
    public class TeamsController : ControllerBase
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IUserRepository _userRepository;

        public TeamsController(
            ITeamRepository teamRepository,
            IUserRepository userRepository)
        {
            _teamRepository = teamRepository;
            _userRepository = userRepository;
        }

        // GET: api/teams
        [HttpGet]
        public async Task<IActionResult> GetTeams([FromQuery] bool includeInactive = false)
        {
            try
            {
                var teams = await _teamRepository.GetAllTeamsAsync(includeInactive);

                var teamDTOs = teams.Select(MapToTeamResponseDTO).ToList();

                return Ok(ApiResponse<List<TeamResponseDTO>>.SuccessResponse(teamDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving teams", ex.Message));
            }
        }

        // GET: api/teams/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeam(int id)
        {
            try
            {
                var team = await _teamRepository.GetTeamByIdAsync(id);
                if (team == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Team not found"));
                }

                var teamDTO = MapToTeamResponseDTO(team);
                return Ok(ApiResponse<TeamResponseDTO>.SuccessResponse(teamDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving team", ex.Message));
            }
        }

        // POST: api/teams
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> CreateTeam([FromBody] CreateTeamRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var team = await _teamRepository.CreateTeamAsync(request);

                // Create audit log
                var currentUserId = GetCurrentUserId();
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "TEAM_CREATED",
                    "Team",
                    team.TeamId.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var teamDTO = MapToTeamResponseDTO(team);

                return CreatedAtAction(nameof(GetTeam), new { id = team.TeamId }, 
                    ApiResponse<TeamResponseDTO>.SuccessResponse(teamDTO, "Team created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating team", ex.Message));
            }
        }

        // PUT: api/teams/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateTeam(int id, [FromBody] UpdateTeamRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var updatedTeam = await _teamRepository.UpdateTeamAsync(id, request);

                // Create audit log
                var currentUserId = GetCurrentUserId();
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "TEAM_UPDATED",
                    "Team",
                    id.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var teamDTO = MapToTeamResponseDTO(updatedTeam);
                return Ok(ApiResponse<TeamResponseDTO>.SuccessResponse(teamDTO, "Team updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating team", ex.Message));
            }
        }

        // GET: api/teams/{id}/members
        [HttpGet("{id}/members")]
        public async Task<IActionResult> GetTeamMembers(int id, [FromQuery] bool includeInactive = false)
        {
            try
            {
                var members = await _teamRepository.GetTeamMembersAsync(id, includeInactive);

                var memberDTOs = members.Select(m => new TeamMemberDTO
                {
                    TeamMemberId = m.TeamMemberId,
                    TeamId = m.TeamId,
                    UserId = m.UserId,
                    Username = m.Username,
                    FullName = m.FullName,
                    Email = m.Email,
                    Role = m.Role,
                    JoinedAt = m.JoinedAt,
                    LeftAt = m.LeftAt,
                    IsActive = m.IsActive,
                    MaxConcurrentTickets = m.MaxConcurrentTickets,
                    SkillLevel = m.SkillLevel,
                    Specializations = m.Specializations,
                    CurrentTicketCount = m.CurrentTicketCount
                }).ToList();

                return Ok(ApiResponse<List<TeamMemberDTO>>.SuccessResponse(memberDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving team members", ex.Message));
            }
        }

        // POST: api/teams/{id}/members
        [HttpPost("{id}/members")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> AddTeamMember(int id, [FromBody] AddTeamMemberRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var member = await _teamRepository.AddTeamMemberAsync(id, request);

                var memberDTO = new TeamMemberDTO
                {
                    TeamMemberId = member.TeamMemberId,
                    TeamId = member.TeamId,
                    UserId = member.UserId,
                    Username = member.Username,
                    FullName = member.FullName,
                    Email = member.Email,
                    Role = member.Role,
                    JoinedAt = member.JoinedAt,
                    LeftAt = member.LeftAt,
                    IsActive = member.IsActive,
                    MaxConcurrentTickets = member.MaxConcurrentTickets,
                    SkillLevel = member.SkillLevel,
                    Specializations = member.Specializations,
                    CurrentTicketCount = member.CurrentTicketCount
                };

                return Ok(ApiResponse<TeamMemberDTO>.SuccessResponse(memberDTO, "Team member added successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error adding team member", ex.Message));
            }
        }

        // DELETE: api/teams/members/{memberId}
        [HttpDelete("members/{memberId}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> RemoveTeamMember(int memberId)
        {
            try
            {
                var success = await _teamRepository.RemoveTeamMemberAsync(memberId);

                if (success)
                {
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Team member removed successfully"));
                }
                else
                {
                    return NotFound(ApiResponse.ErrorResponse("Team member not found"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error removing team member", ex.Message));
            }
        }

        // GET: api/teams/availability
        [HttpGet("availability")]
        public async Task<IActionResult> GetUserAvailability([FromQuery] GetUserAvailabilityRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var availability = await _teamRepository.GetUserAvailabilityAsync(
                    request.UserId, 
                    request.StartDate, 
                    request.EndDate
                );

                var availabilityDTOs = availability.Select(a => new UserAvailabilityDTO
                {
                    AvailabilityId = a.AvailabilityId,
                    UserId = a.UserId,
                    AvailabilityType = a.AvailabilityType,
                    StartDateTime = a.StartDateTime,
                    EndDateTime = a.EndDateTime,
                    Reason = a.Reason,
                    IsRecurring = a.IsRecurring,
                    RecurrencePattern = a.RecurrencePattern,
                    CreatedAt = a.CreatedAt
                }).ToList();

                return Ok(ApiResponse<List<UserAvailabilityDTO>>.SuccessResponse(availabilityDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving user availability", ex.Message));
            }
        }

        // POST: api/teams/availability
        [HttpPost("availability")]
        public async Task<IActionResult> SetUserAvailability([FromBody] SetUserAvailabilityRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var availability = await _teamRepository.SetUserAvailabilityAsync(request);

                var availabilityDTO = new UserAvailabilityDTO
                {
                    AvailabilityId = availability.AvailabilityId,
                    UserId = availability.UserId,
                    AvailabilityType = availability.AvailabilityType,
                    StartDateTime = availability.StartDateTime,
                    EndDateTime = availability.EndDateTime,
                    Reason = availability.Reason,
                    IsRecurring = availability.IsRecurring,
                    RecurrencePattern = availability.RecurrencePattern,
                    CreatedAt = availability.CreatedAt
                };

                return Ok(ApiResponse<UserAvailabilityDTO>.SuccessResponse(availabilityDTO, "Availability set successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error setting user availability", ex.Message));
            }
        }

        // POST: api/teams/best-available
        [HttpPost("best-available")]
        public async Task<IActionResult> GetBestAvailableUser([FromBody] GetBestAvailableUserRequestDTO request)
        {
            try
            {
                var user = await _teamRepository.GetBestAvailableUserAsync(request);

                if (user == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("No available users found"));
                }

                var userDTO = new BestAvailableUserDTO
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    FullName = user.FullName,
                    MaxConcurrentTickets = user.MaxConcurrentTickets,
                    CurrentTicketCount = user.CurrentTicketCount,
                    SkillLevel = user.SkillLevel,
                    LoadPercentage = user.LoadPercentage
                };

                return Ok(ApiResponse<BestAvailableUserDTO>.SuccessResponse(userDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error getting best available user", ex.Message));
            }
        }

        // POST: api/teams/log-assignment
        [HttpPost("log-assignment")]
        public async Task<IActionResult> LogAssignment([FromBody] LogAssignmentRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                await _teamRepository.LogAssignmentAsync(request);
                return Ok(ApiResponse<object>.SuccessResponse(null, "Assignment logged successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error logging assignment", ex.Message));
            }
        }

        // GET: api/teams/statistics
        [HttpGet("statistics")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> GetTeamStatistics()
        {
            try
            {
                var statistics = await _teamRepository.GetTeamStatisticsAsync();

                var statsDTOs = statistics.Select(s => new TeamStatisticsDTO
                {
                    TeamId = s.TeamId,
                    TeamName = s.TeamName,
                    TeamCode = s.TeamCode,
                    MemberCount = s.MemberCount,
                    ActiveTickets = s.ActiveTickets,
                    ResolvedTickets = s.ResolvedTickets,
                    AvgResolutionHours = s.AvgResolutionHours,
                    TotalCapacity = s.TotalCapacity,
                    CapacityUtilization = s.CapacityUtilization
                }).ToList();

                return Ok(ApiResponse<List<TeamStatisticsDTO>>.SuccessResponse(statsDTOs));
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

        private TeamResponseDTO MapToTeamResponseDTO(Models.Team team)
        {
            return new TeamResponseDTO
            {
                TeamId = team.TeamId,
                TeamName = team.TeamName,
                TeamCode = team.TeamCode,
                Description = team.Description,
                TeamLeadUserId = team.TeamLeadUserId,
                TeamLeadUsername = team.TeamLeadUsername,
                TeamLeadFullName = team.TeamLeadFullName,
                IsActive = team.IsActive,
                MaxConcurrentTickets = team.MaxConcurrentTickets,
                WorkingHoursStart = team.WorkingHoursStart,
                WorkingHoursEnd = team.WorkingHoursEnd,
                TimeZone = team.TimeZone,
                CreatedAt = team.CreatedAt,
                UpdatedAt = team.UpdatedAt,
                MemberCount = team.MemberCount,
                ActiveTicketCount = team.ActiveTicketCount
            };
        }
    }
}
