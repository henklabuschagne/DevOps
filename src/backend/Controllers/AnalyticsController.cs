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
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsRepository _analyticsRepository;

        public AnalyticsController(IAnalyticsRepository analyticsRepository)
        {
            _analyticsRepository = analyticsRepository;
        }

        // GET: api/analytics/dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardOverview([FromQuery] AnalyticsQueryDTO query)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var userRole = GetCurrentUserRole();

                var overview = await _analyticsRepository.GetDashboardOverviewAsync(
                    currentUserId,
                    userRole,
                    query.StartDate,
                    query.EndDate
                );

                var dto = new DashboardOverviewDTO
                {
                    TotalTickets = overview.TotalTickets,
                    OpenTickets = overview.OpenTickets,
                    InProgressTickets = overview.InProgressTickets,
                    ResolvedTickets = overview.ResolvedTickets,
                    ClosedTickets = overview.ClosedTickets,
                    OverdueTickets = overview.OverdueTickets,
                    AvgResolutionTimeHours = overview.AvgResolutionTimeHours,
                    Trends = overview.Trends?.Select(t => new TicketTrendDTO
                    {
                        Date = t.Date,
                        CreatedCount = t.CreatedCount,
                        ResolvedCount = t.ResolvedCount
                    }).ToList(),
                    PriorityDistribution = overview.PriorityDistribution?.Select(p => new PriorityDistributionDTO
                    {
                        Priority = p.Priority,
                        Count = p.Count
                    }).ToList()
                };

                return Ok(ApiResponse<DashboardOverviewDTO>.SuccessResponse(dto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving dashboard overview", ex.Message));
            }
        }

        // GET: api/analytics/tickets/status
        [HttpGet("tickets/status")]
        public async Task<IActionResult> GetTicketStatsByStatus([FromQuery] ClientAnalyticsQueryDTO query)
        {
            try
            {
                var stats = await _analyticsRepository.GetTicketStatsByStatusAsync(
                    query.StartDate,
                    query.EndDate,
                    query.ClientId
                );

                var dtos = stats.Select(s => new TicketStatsByStatusDTO
                {
                    Status = s.Status,
                    Count = s.Count,
                    AvgAgeHours = s.AvgAgeHours,
                    CriticalCount = s.CriticalCount,
                    HighCount = s.HighCount,
                    MediumCount = s.MediumCount,
                    LowCount = s.LowCount
                }).ToList();

                return Ok(ApiResponse<List<TicketStatsByStatusDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving ticket stats", ex.Message));
            }
        }

        // GET: api/analytics/team/performance
        [HttpGet("team/performance")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> GetTeamPerformanceMetrics([FromQuery] AnalyticsQueryDTO query)
        {
            try
            {
                var metrics = await _analyticsRepository.GetTeamPerformanceMetricsAsync(
                    query.StartDate,
                    query.EndDate
                );

                var dtos = metrics.Select(m => new TeamPerformanceMetricsDTO
                {
                    MemberId = m.MemberId,
                    UserId = m.UserId,
                    Username = m.Username,
                    FullName = m.FullName,
                    CurrentCapacity = m.CurrentCapacity,
                    MaxCapacity = m.MaxCapacity,
                    TotalAssignedTickets = m.TotalAssignedTickets,
                    CompletedTicketsCount = m.CompletedTicketsCount,
                    CompletionRate = m.CompletionRate,
                    AvgResolutionTimeHours = m.AvgResolutionTimeHours,
                    CurrentActiveTickets = m.CurrentActiveTickets,
                    CriticalTickets = m.CriticalTickets,
                    PeriodAvgResolutionHours = m.PeriodAvgResolutionHours
                }).ToList();

                return Ok(ApiResponse<List<TeamPerformanceMetricsDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving team performance", ex.Message));
            }
        }

        // GET: api/analytics/clients/activity
        [HttpGet("clients/activity")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> GetClientActivitySummary([FromQuery] ClientActivityQueryDTO query)
        {
            try
            {
                var summary = await _analyticsRepository.GetClientActivitySummaryAsync(
                    query.StartDate,
                    query.EndDate,
                    query.TopN
                );

                var dtos = summary.Select(s => new ClientActivitySummaryDTO
                {
                    ClientId = s.ClientId,
                    ClientName = s.ClientName,
                    IsActive = s.IsActive,
                    TotalTickets = s.TotalTickets,
                    OpenTickets = s.OpenTickets,
                    ResolvedTickets = s.ResolvedTickets,
                    AvgResolutionHours = s.AvgResolutionHours,
                    LastTicketDate = s.LastTicketDate
                }).ToList();

                return Ok(ApiResponse<List<ClientActivitySummaryDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving client activity", ex.Message));
            }
        }

        // GET: api/analytics/tickets/types
        [HttpGet("tickets/types")]
        public async Task<IActionResult> GetTicketTypeDistribution([FromQuery] AnalyticsQueryDTO query)
        {
            try
            {
                var distribution = await _analyticsRepository.GetTicketTypeDistributionAsync(
                    query.StartDate,
                    query.EndDate
                );

                var dtos = distribution.Select(d => new TicketTypeDistributionDTO
                {
                    TypeId = d.TypeId,
                    TypeName = d.TypeName,
                    Category = d.Category,
                    TotalTickets = d.TotalTickets,
                    AvgResolutionHours = d.AvgResolutionHours,
                    ResolvedCount = d.ResolvedCount,
                    ResolutionRate = d.ResolutionRate
                }).ToList();

                return Ok(ApiResponse<List<TicketTypeDistributionDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving ticket type distribution", ex.Message));
            }
        }

        // GET: api/analytics/sla/compliance
        [HttpGet("sla/compliance")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> GetSLAComplianceReport([FromQuery] AnalyticsQueryDTO query)
        {
            try
            {
                var report = await _analyticsRepository.GetSLAComplianceReportAsync(
                    query.StartDate,
                    query.EndDate
                );

                var dtos = report.Select(r => new SLAComplianceReportDTO
                {
                    Priority = r.Priority,
                    TotalTickets = r.TotalTickets,
                    OnTimeResolutions = r.OnTimeResolutions,
                    LateResolutions = r.LateResolutions,
                    CurrentlyOverdue = r.CurrentlyOverdue,
                    ComplianceRate = r.ComplianceRate
                }).ToList();

                return Ok(ApiResponse<List<SLAComplianceReportDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving SLA compliance report", ex.Message));
            }
        }

        // GET: api/analytics/trends
        [HttpGet("trends")]
        public async Task<IActionResult> GetTimeBasedAnalytics([FromQuery] TimeBasedAnalyticsQueryDTO query)
        {
            try
            {
                var analytics = await _analyticsRepository.GetTimeBasedAnalyticsAsync(
                    query.StartDate,
                    query.EndDate,
                    query.Granularity
                );

                var dtos = analytics.Select(a => new TimeBasedAnalyticsDTO
                {
                    Period = a.Period,
                    Year = a.Year,
                    Week = a.Week,
                    Month = a.Month,
                    TicketsCreated = a.TicketsCreated,
                    TicketsResolved = a.TicketsResolved,
                    CriticalPercentage = a.CriticalPercentage
                }).ToList();

                return Ok(ApiResponse<List<TimeBasedAnalyticsDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving time-based analytics", ex.Message));
            }
        }

        // GET: api/analytics/users/activity
        [HttpGet("users/activity")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetUserActivityAnalytics([FromQuery] UserActivityQueryDTO query)
        {
            try
            {
                var analytics = await _analyticsRepository.GetUserActivityAnalyticsAsync(
                    query.UserId,
                    query.StartDate,
                    query.EndDate
                );

                var dtos = analytics.Select(a => new UserActivityAnalyticsDTO
                {
                    UserId = a.UserId,
                    Username = a.Username,
                    FullName = a.FullName,
                    Role = a.Role,
                    TicketsHandled = a.TicketsHandled,
                    TicketsCreated = a.TicketsCreated,
                    TicketsAssigned = a.TicketsAssigned,
                    CommentsAdded = a.CommentsAdded,
                    AuditActions = a.AuditActions,
                    LastActivityDate = a.LastActivityDate
                }).ToList();

                return Ok(ApiResponse<List<UserActivityAnalyticsDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving user activity", ex.Message));
            }
        }

        // ===== DASHBOARD WIDGETS =====

        // GET: api/analytics/widgets
        [HttpGet("widgets")]
        public async Task<IActionResult> GetUserWidgets()
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var widgets = await _analyticsRepository.GetUserWidgetsAsync(currentUserId);

                var dtos = widgets.Select(w => new DashboardWidgetDTO
                {
                    WidgetId = w.WidgetId,
                    UserId = w.UserId,
                    WidgetType = w.WidgetType,
                    WidgetTitle = w.WidgetTitle,
                    Configuration = w.Configuration,
                    Position = w.Position,
                    Size = w.Size,
                    IsVisible = w.IsVisible,
                    CreatedAt = w.CreatedAt,
                    UpdatedAt = w.UpdatedAt
                }).ToList();

                return Ok(ApiResponse<List<DashboardWidgetDTO>>.SuccessResponse(dtos));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving widgets", ex.Message));
            }
        }

        // POST: api/analytics/widgets
        [HttpPost("widgets")]
        public async Task<IActionResult> CreateWidget([FromBody] CreateDashboardWidgetRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var widget = await _analyticsRepository.CreateWidgetAsync(currentUserId, request);

                var dto = new DashboardWidgetDTO
                {
                    WidgetId = widget.WidgetId,
                    UserId = widget.UserId,
                    WidgetType = widget.WidgetType,
                    WidgetTitle = widget.WidgetTitle,
                    Configuration = widget.Configuration,
                    Position = widget.Position,
                    Size = widget.Size,
                    IsVisible = widget.IsVisible,
                    CreatedAt = widget.CreatedAt,
                    UpdatedAt = widget.UpdatedAt
                };

                return Ok(ApiResponse<DashboardWidgetDTO>.SuccessResponse(dto, "Widget created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating widget", ex.Message));
            }
        }

        // PUT: api/analytics/widgets/{id}
        [HttpPut("widgets/{id}")]
        public async Task<IActionResult> UpdateWidget(int id, [FromBody] UpdateDashboardWidgetRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var widget = await _analyticsRepository.UpdateWidgetAsync(id, currentUserId, request);

                var dto = new DashboardWidgetDTO
                {
                    WidgetId = widget.WidgetId,
                    UserId = widget.UserId,
                    WidgetType = widget.WidgetType,
                    WidgetTitle = widget.WidgetTitle,
                    Configuration = widget.Configuration,
                    Position = widget.Position,
                    Size = widget.Size,
                    IsVisible = widget.IsVisible,
                    CreatedAt = widget.CreatedAt,
                    UpdatedAt = widget.UpdatedAt
                };

                return Ok(ApiResponse<DashboardWidgetDTO>.SuccessResponse(dto, "Widget updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating widget", ex.Message));
            }
        }

        // DELETE: api/analytics/widgets/{id}
        [HttpDelete("widgets/{id}")]
        public async Task<IActionResult> DeleteWidget(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var success = await _analyticsRepository.DeleteWidgetAsync(id, currentUserId);

                if (success)
                {
                    return Ok(ApiResponse<object>.SuccessResponse(null, "Widget deleted successfully"));
                }
                else
                {
                    return NotFound(ApiResponse.ErrorResponse("Widget not found or unauthorized"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error deleting widget", ex.Message));
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        private string GetCurrentUserRole()
        {
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            return roleClaim ?? "delivery";
        }
    }
}
